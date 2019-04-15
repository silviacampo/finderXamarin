using System;
using System.Collections.Generic;
using testXamarin.Models;
using Xamarin.Forms;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using testXamarin.BLEModels;

namespace testXamarin.Services
{
	public partial class BaseComService : IBaseComService
	{
		private static DateTime UnixTimestampToDateTime(string time)
		{
			double unixTime = double.Parse(time);
			DateTime unixStart = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
			long unixTimeStampInTicks = (long)(unixTime * TimeSpan.TicksPerSecond);
			return new DateTime(unixStart.Ticks + unixTimeStampInTicks, System.DateTimeKind.Utc);
		}

		protected void UpdateLastMessage(string HWId)
		{
			var ba = bases.FirstOrDefault(b => b.HWId == HWId);
			if (ba != null)
			{
				ba.LastMessage = DateTime.Now;
			}
		}


		public CollarStatus BuildCollarStatus(string HWId, Dictionary<string,string> values) {
			string collarn = values.First(v => v.Key == "CollarNumber").Value;
			var collarnumber = byte.Parse(collarn);
			var basenumber = bases.FirstOrDefault(a => a.HWId == HWId).BaseNumber;
			var co = collars.Find(c => c.CollarNumber == collarnumber);
			co.IsConnected = true;
			//TODO: which one locks or seconds
			co.IsGPSConnected = byte.Parse(values.First(v => v.Key == "GpsLocks").Value) != 0;

			if (co.RadioStrengths == null) {
				co.RadioStrengths = new List<RadioStrength>();
			}

			var collarLora = 0;
			var collarLoraKey = values.FirstOrDefault(v => v.Key == "LoraCollarPower");
			if (collarLoraKey.Key != null) {
			collarLora = int.Parse(collarLoraKey.Value);
			}
			var baseLora = 0;
			var baseLoraKey = values.FirstOrDefault(v => v.Key == "LoraBasePower");
			if (baseLoraKey.Key != null)
			{
				baseLora = int.Parse(baseLoraKey.Value);
			}

			var radioStrength = co.RadioStrengths.FirstOrDefault(r => r.BaseNumber == basenumber);
			if (radioStrength == null)
			{
				co.RadioStrengths.Add(new RadioStrength() { BaseNumber = basenumber, BaseRadio = baseLora, CollarRadio = collarLora });
			}
			else
			{
				radioStrength.CollarRadio = collarLora;
				radioStrength.BaseRadio = baseLora;
			}

			co.Radio = co.RadioStrengths.Sum(r => r.CollarRadio) / co.RadioStrengths.Count();

			co.Battery = int.Parse(values.First(v => v.Key == "BatVoltage").Value);
			CollarStatus cs = new CollarStatus
			{
				CollarNumber = co.CollarNumber,
				BaseNumber = bases.FirstOrDefault(a => a.HWId == HWId).BaseNumber,
				IsConnected = true,
				ConnectedTo = "Me",
				IsGPSConnected = co.IsGPSConnected,
				Battery = co.Battery,
				Radio = co.Radio
			};
			return cs;
		}

		public BaseStatus BuildBaseStatus(string HWId, Dictionary<string, string> values) {
			var ba2 = bases.FirstOrDefault(a => a.HWId == HWId);
			//TODO
			ba2.IsPlugged = int.Parse(values.First(v => v.Key == "UsbVoltage").Value) != 0;
			byte chargingStatus = byte.Parse(values.First(v => v.Key == "ChargingStatus").Value);
			//1= charging , 2=no battery
			ba2.IsCharging = chargingStatus % 2 == 1;
			ba2.HasBattery = (chargingStatus % 4) / 2 == 1;
			List<RadioStrength> strengths = collars.Where(c => c.RadioStrengths != null).SelectMany(c => c.RadioStrengths).Where(s => s.BaseNumber == ba2.BaseNumber).ToList();
			ba2.Radio = 0;
			if (strengths.Count() > 0)
			{
				ba2.Radio = strengths.Sum(s => s.BaseRadio) / strengths.Count();  // int.Parse(values.First(v => v.Item1 == "LoraRxPower").Item2);
			}
			ba2.Battery = int.Parse(values.First(v => v.Key == "BatVoltage").Value);
			BaseStatus bas = new BaseStatus
			{
				BaseNumber = ba2.BaseNumber,
				IsConnected = true,
				ConnectedTo = "Me",
				IsPlugged = ba2.IsPlugged,
				IsCharging = ba2.IsCharging,
				HasBattery = ba2.HasBattery,
				Battery = ba2.Battery,
				Radio = ba2.Radio
			};
			return bas;
		}

		public GPSPoint BuildGPSPoint(string HWId, Dictionary<string, string> values)
		{
			GPSPoint point = new GPSPoint
			{
				CollarNumber = byte.Parse(values.First(v => v.Key == "CollarNumber").Value),
				CreatedDate = UnixTimestampToDateTime(values.First(v => v.Key == "Epoch").Value),
				Latitude = double.Parse(values.First(v => v.Key == "Latitude").Value) / 10000000f,
				Longitude = double.Parse(values.First(v => v.Key == "Longitude").Value) / 10000000f
			};
			return point;
		}

		protected void HandleMessages(byte[] data, string HWId)
		{
			try
			{
                logger.Debug($"Receive message {HWId}");
				byte[] bytes = data;
				MessagingCenter.Send<IBaseComService, Models.Packet>(this, MessagingCenterService.Items.Packet.ToString(), new Models.Packet() { Data = bytes, HWId = HWId });
				var pq = BLEModels.Packet.Packet.DeserializeAndValidate(bytes);
				List<Tuple<string, string>> values = pq.GetValues();
                logger.Debug($"{pq.ToString()}");
				byte addr = pq.GetCollar();

				if (pq.Header.Command == BLEModels.Packet.PacketType.Acknowledge)
				{
					var ba = connectedBases.FirstOrDefault(b => b.HWId == HWId);
					if (ba != null)
					{
						var receivedMessage = new BLEModels.Packet.MessageToBase() {
							Command = byte.Parse(values.First(v => v.Item1 == "Command").Item2),
							CollarNumber = byte.Parse(values.First(v => v.Item1 == "CollarNumber").Item2),
							ExtendedData = byte.Parse(values.First(v => v.Item1 == "ExtendedData").Item2),
							Index = uint.Parse(values.First(v => v.Item1 == "Index").Item2)
						};

						var msg = ba.MessagesToSend.OrderBy(m => m.MessageId).FirstOrDefault(m => m.Command == receivedMessage.Command && m.CollarNumber == receivedMessage.CollarNumber && m.ExtendedData == receivedMessage.ExtendedData && m.Index == receivedMessage.Index);
						if (msg != null)
						{
                            logger.Debug($"ack message {msg.MessageId} received");

							var returnValue = byte.Parse(values.First(v => v.Item1 == "Return").Item2);
							if (returnValue == 0)
								ba.MessagesToSend.Remove(msg);
							else
							{
								msg.Return = returnValue;
								if (msg.Attempt >= MessageMaxAttempts)
								{
									ba.MessagesToSend.Remove(msg);
                                    logger.Debug($"message {msg.MessageId} dump");
                                    logger.Debug($"{ba.MessagesToSend.Count} messages in queue");
								}
							}

							Task.Run(async () =>
							{
								await WriteMessageAsync(ba);
                                logger.Debug($"message {ba.MessagesToSend[0].MessageId} sent for ack");
                                logger.Debug($"{ba.MessagesToSend.Count} messages in queue");
							});
						}
					}
				}
				else
				{
					if (addr == 0)
					{
						//base info
						switch ((byte)pq.Header.Command)
						{
							case (byte)BLEModels.Packet.PacketType.FileVersion:
								BLEModels.Packet.FileDescriptorType FileType = (BLEModels.Packet.FileDescriptorType)Enum.Parse(typeof(BLEModels.Packet.FileDescriptorType), (values.First(v => v.Item1 == "FileType").Item2));
								byte VersionMayor = byte.Parse(values.First(v => v.Item1 == "VersionMayor").Item2);
								byte VersionMinor = byte.Parse(values.First(v => v.Item1 == "VersionMinor").Item2);
								byte VersionBuild = byte.Parse(values.First(v => v.Item1 == "VersionBuild").Item2);
								byte VersionRevision = byte.Parse(values.First(v => v.Item1 == "VersionRevision").Item2);
								string fullfilename = string.Empty;
								switch (FileType)
								{
									case BLEModels.Packet.FileDescriptorType.GpsEphemeris:
										fullfilename = _downloadFileService.BuildFileDownloadFilename(GlobalService.GPSFilename, GlobalService.GPSExtension, VersionMayor, VersionMinor, VersionBuild, VersionRevision);
										break;
									case BLEModels.Packet.FileDescriptorType.BaseBleUpdate:
										fullfilename = _downloadFileService.BuildFileDownloadFilename(GlobalService.BaseBLEUpdateFilename, GlobalService.BaseBLEUpdateExtension, VersionMayor, VersionMinor, VersionBuild, VersionRevision);
										break;
									case BLEModels.Packet.FileDescriptorType.BaseLoraUpdate:
										fullfilename = _downloadFileService.BuildFileDownloadFilename(GlobalService.BaseLoraUpdateFilename, GlobalService.BaseLoraUpdateExtension, VersionMayor, VersionMinor, VersionBuild, VersionRevision);
										break;
									case BLEModels.Packet.FileDescriptorType.BaseConfig:
										fullfilename = _downloadFileService.BuildFileDownloadFilename(GlobalService.BaseConfigFilename, GlobalService.BaseConfigExtension, VersionMayor, VersionMinor, VersionBuild, VersionRevision);
										break;
									case BLEModels.Packet.FileDescriptorType.CollarConfig:
										fullfilename = _downloadFileService.BuildFileDownloadFilename(GlobalService.CollarConfigFilename, GlobalService.CollarConfigExtension, VersionMayor, VersionMinor, VersionBuild, VersionRevision);
										break;
									case BLEModels.Packet.FileDescriptorType.CollarLoraUpdate:
										fullfilename = _downloadFileService.BuildFileDownloadFilename(GlobalService.CollarLoraUpdateFilename, GlobalService.CollarLoraUpdateExtension, VersionMayor, VersionMinor, VersionBuild, VersionRevision);
										break;
									case BLEModels.Packet.FileDescriptorType.GpsUpdate:
										fullfilename = _downloadFileService.BuildFileDownloadFilename(GlobalService.CollarGPSUpdateFilename, GlobalService.CollarGPSUpdateExtension, VersionMayor, VersionMinor, VersionBuild, VersionRevision);
										break;
									default:
										break;
								}
								string path = _downloadFileService.BuildFileDownloadPath(FileType.ToString(), fullfilename);

								FileInfo f = new FileInfo(path);
								if (Directory.Exists(f.DirectoryName))
								{
									DirectoryInfo dir = new DirectoryInfo(f.DirectoryName);
									FileInfo fi = dir.GetFiles().OrderByDescending(c => c.CreationTime).FirstOrDefault();
									if (fi != null && fi.FullName != path)
									{
										//Base has an outdated version of the file, so should download a new one
										BLEModels.ConnectedBaseDevice ba = connectedBases.FirstOrDefault(d => d.HWId == HWId);
										Task.Run(async () =>
										{
											await SendDownloadFileAsync(ba, fi.FullName);
										});
									}
								}

								break;
                            case (byte)BLEModels.Packet.PacketType.BaseStatus:
								#region BaseStatus
								var ba2 = bases.FirstOrDefault(a => a.HWId == HWId);
                                //TODO
                                ba2.IsPlugged = int.Parse(values.First(v => v.Item1 == "UsbVoltage").Item2) != 0;
                                byte chargingStatus = byte.Parse(values.First(v => v.Item1 == "ChargingStatus").Item2);
                                    //1= charging , 2=no battery
                                ba2.IsCharging = chargingStatus % 2 == 1;
                                ba2.HasBattery = (chargingStatus % 4)/2 == 1;
								List<RadioStrength> strengths = collars.Where(c => c.RadioStrengths != null).SelectMany(c => c.RadioStrengths).Where(s => s.BaseNumber == ba2.BaseNumber).ToList();
								ba2.Radio = 0;
								if (strengths.Count() > 0)
								{
									ba2.Radio = strengths.Sum(s => s.BaseRadio) / strengths.Count();  // int.Parse(values.First(v => v.Item1 == "LoraRxPower").Item2);
								}
								ba2.Battery = int.Parse(values.First(v => v.Item1 == "BatVoltage").Item2);
                                BaseStatus bas = new BaseStatus
                                {
									BaseNumber = ba2.BaseNumber,
									IsConnected = true,
                                    ConnectedTo = "Me",
                                    IsPlugged = ba2.IsPlugged,
                                    IsCharging = ba2.IsCharging,
                                    HasBattery = ba2.HasBattery,
                                    Battery = ba2.Battery,
                                    Radio = ba2.Radio
                                };
                                MessagingCenter.Send<IBaseComService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), bas);
								#endregion
								break;
                            default:
								break;
						}

					}
					else
					{
						//collar info
						switch ((byte)pq.Header.Command)
						{
							case (byte)BLEModels.Packet.PacketType.ConnectionInfo:
								string unitid = values.First(v => v.Item1 == "UnitId").Item2;
								var hwid = int.Parse(unitid);
								var b = collars.Find(c => c.HWId == hwid);
								b.IsConnected = true;
								CollarStatus bs = new CollarStatus
								{
									CollarNumber = b.CollarNumber,
									BaseNumber = bases.FirstOrDefault(a => a.HWId == HWId).BaseNumber,
									IsConnected = b.IsConnected,
									ConnectedTo = "Me",
									IsGPSConnected = false,
									Battery = 0,
									Radio = 0
								};
								MessagingCenter.Send<IBaseComService, CollarStatus>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString(), bs);
								break;
							case (byte)BLEModels.Packet.PacketType.CollarStatus:
								#region CollarStatus
								string collarn = values.First(v => v.Item1 == "CollarNumber").Item2;
								var collarnumber = byte.Parse(collarn);
								var basenumber = bases.FirstOrDefault(a => a.HWId == HWId).BaseNumber;
								var co = collars.Find(c => c.CollarNumber == collarnumber);
								co.IsConnected = true;
								//TODO: which one locks or seconds
								co.IsGPSConnected = byte.Parse(values.First(v => v.Item1 == "GpsLocks").Item2) != 0;

								if (co.RadioStrengths == null)
								{
									co.RadioStrengths = new List<RadioStrength>();
								}

								var collarLora = 0;
								var collarLoraKey = values.FirstOrDefault(v => v.Item1 == "LoraCollarPower");
								if (collarLoraKey.Item1 != null)
								{
									collarLora = int.Parse(collarLoraKey.Item2);
								}
								var baseLora = 0;
								var baseLoraKey = values.FirstOrDefault(v => v.Item1 == "LoraBasePower");
								if (baseLoraKey.Item1 != null)
								{
									baseLora = int.Parse(baseLoraKey.Item2);
								}

								var radioStrength = co.RadioStrengths.FirstOrDefault(r => r.BaseNumber == basenumber);
								if (radioStrength == null)
								{
									co.RadioStrengths.Add(new RadioStrength() { BaseNumber = basenumber, BaseRadio = baseLora, CollarRadio = collarLora });
								}
								else
								{
									radioStrength.CollarRadio = collarLora;
									radioStrength.BaseRadio = baseLora;
								}

								co.Radio = co.RadioStrengths.Sum(r=>r.CollarRadio)/co.RadioStrengths.Count();

								co.Battery = int.Parse(values.First(v => v.Item1 == "BatVoltage").Item2);
								CollarStatus cs = new CollarStatus
								{
									CollarNumber = co.CollarNumber,
									BaseNumber = bases.FirstOrDefault(a => a.HWId == HWId).BaseNumber,
									IsConnected = true,
									ConnectedTo = "Me",
									IsGPSConnected = co.IsGPSConnected,
									Battery = co.Battery,
									Radio = co.Radio
								};
								MessagingCenter.Send<IBaseComService, CollarStatus>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString(), cs);
								#endregion
								break;
							case (byte)BLEModels.Packet.PacketType.GpsPoint:
								GPSPoint point = new GPSPoint
								{
									CollarNumber = byte.Parse(values.First(v => v.Item1 == "CollarNumber").Item2),
									CreatedDate = UnixTimestampToDateTime(values.First(v => v.Item1 == "Epoch").Item2),
									Latitude = double.Parse(values.First(v => v.Item1 == "Latitude").Item2) / 10000000f,
									Longitude = double.Parse(values.First(v => v.Item1 == "Longitude").Item2) / 10000000f
								};
								MessagingCenter.Send<IBaseComService, GPSPoint>(this, MessagingCenterService.Items.UpdateCollarGPS.ToString(), point);
								break;
							default:
								break;
						}
					}
				}
			}
			catch (Exception e)
			{
			}
		}
	}
}
