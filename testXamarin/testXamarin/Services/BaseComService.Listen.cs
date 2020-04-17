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

		protected void UpdateLastMessage(uint HWId, byte CollarNumber)
		{
			var ba = bases.FirstOrDefault(b => b.HWId == HWId);
			if (ba != null)
			{
				ba.LastMessage = DateTime.Now;
				if (CollarNumber > 0)
				{
					if (ba.Collars == null) {
						ba.Collars = new List<BLEModels.Collar>();
					}
					if (CollarNumber != 0 && !ba.Collars.Exists(b => b.CollarNumber == CollarNumber)) {
						ba.Collars.Add(new BLEModels.Collar()
						{
							CollarNumber = CollarNumber,
							BaseNumber = ba.BaseNumber
						});
					}
					var co = ba.Collars.FirstOrDefault(b => b.CollarNumber == CollarNumber);
					co.LastMessage = DateTime.Now;
				}
			}
		}

		public CollarStatus ParseCollarStatus(string HWId, Dictionary<string,string> values, out BaseStatus bs) {
			string collarn = values.First(v => v.Key == "CollarNumber").Value;
			var collarnumber = byte.Parse(collarn);
			var @base = bases.FirstOrDefault(a => a.HWId == uint.Parse(HWId));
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

			var radioStrength = co.RadioStrengths.FirstOrDefault(r => r.BaseNumber == @base.BaseNumber);
			if (radioStrength == null)
			{
				co.RadioStrengths.Add(new RadioStrength() { BaseNumber = @base.BaseNumber, BaseRadio = baseLora, CollarRadio = collarLora });
			}
			else
			{
				radioStrength.CollarRadio = collarLora;
				radioStrength.BaseRadio = baseLora;
			}

			co.Radio = co.RadioStrengths.Sum(r => r.CollarRadio) / co.RadioStrengths.Count();

			co.Battery = int.Parse(values.First(v => v.Key == "BatVoltage").Value);

			if (!@base.Collars.Contains(co))
			{
				@base.Collars.Add(co);
			}

			CollarStatus cs = new CollarStatus
			{
				CollarNumber = co.CollarNumber,
				BaseNumber = @base.BaseNumber,
				IsConnected = true,
				ConnectedTo = @base.Name,
				IsGPSConnected = co.IsGPSConnected,
				Battery = co.Battery,
				Radio = co.Radio
			};

			List<RadioStrength> strengths = collars.Where(c => c.RadioStrengths != null).SelectMany(c => c.RadioStrengths).Where(s => s.BaseNumber == @base.BaseNumber).ToList();
			@base.Radio = 0;
			if (strengths.Count() > 0)
			{
				@base.Radio = strengths.Sum(s => s.BaseRadio) / strengths.Count();  // int.Parse(values.First(v => v.Item1 == "LoraRxPower").Item2);
			}
			bs = new BaseStatus
			{
				BaseNumber = @base.BaseNumber,
				IsConnected = true,
				ConnectedTo = "Me",
				IsPlugged = @base.IsPlugged,
				IsCharging = @base.IsCharging,
				HasBattery = @base.HasBattery,
				Battery = @base.Battery,
				Radio = @base.Radio
			};
			return cs;
		}

        public CollarStatus ParseConnectionInfo(string HWId, Dictionary<string, string> values) {
            string unitid = values.First(v => v.Key == "UnitId").Value;
            var hwid = int.Parse(unitid);
            var @base = bases.FirstOrDefault(a => a.HWId == uint.Parse(HWId));
            CollarStatus bs = null;
            if (collars.Exists(c => c.HWId == hwid))
            { 
            var b = collars.Find(c => c.HWId == hwid);
            b.IsConnected = true;
            bs = new CollarStatus
            {
                CollarNumber = b.CollarNumber,
                BaseNumber = bases.FirstOrDefault(a => a.HWId == uint.Parse(HWId)).BaseNumber,
                IsConnected = b.IsConnected,
                ConnectedTo = @base.Name,
                IsGPSConnected = false,
                Battery = 0,
                Radio = 0
            }; }
			return bs;
		}

		public BaseStatus ParseBaseStatus(string HWId, Dictionary<string, string> values) {
			var ba2 = bases.FirstOrDefault(a => a.HWId == uint.Parse(HWId));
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

		public GPSPoint ParseGPSPoint(string HWId, Dictionary<string, string> values)
		{
            byte errorSats = byte.Parse(values.First(v => v.Key == "ErrorSats").Value);
            byte flags = byte.Parse(values.First(v => v.Key == "Flags").Value);
            byte[] ErrorGps = { 1, 2, 3, 4, 5, 6, 7, 8, 10, 12, 15, 18, 22, 28, 36, 50 ,150};   //Gps error in mts (aprox)

            GPSPoint point = new GPSPoint
            {
                CollarNumber = byte.Parse(values.First(v => v.Key == "CollarNumber").Value),
                CreatedDate = UnixTimestampToDateTime(values.First(v => v.Key == "Epoch").Value),
                Latitude = double.Parse(values.First(v => v.Key == "Latitude").Value) / 10000000f,
                Longitude = double.Parse(values.First(v => v.Key == "Longitude").Value) / 10000000f,
//                GpsValid = flags / 128 == 1,
                Encripted = flags % 64 / 32 == 1,
                //ActivityLevel = flags % 16,
                GpsError = ErrorGps[errorSats / 16],
                GpsSatellites = (byte) (errorSats % 16),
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
				Dictionary<string, string> values = pq.GetValues();
                logger.Debug($"{pq.ToString()}");
				byte addr = pq.GetCollar();

				if (pq.Header.Command == BLEModels.Packet.PacketType.Acknowledge)
				{
					var ba = connectedBases.FirstOrDefault(b => b.HWId == uint.Parse(HWId));
					if (ba != null)
					{
						var receivedMessage = new BLEModels.Packet.MessageToBase() {
							Command = byte.Parse(values.First(v => v.Key == "Command").Value),
							CollarNumber = byte.Parse(values.First(v => v.Key == "CollarNumber").Value),
							ExtendedData = byte.Parse(values.First(v => v.Key == "ExtendedData").Value),
							Index = uint.Parse(values.First(v => v.Key == "Index").Value)
						};

						var msg = ba.MessagesToSend.OrderBy(m => m.MessageId).FirstOrDefault(m => m.Command == receivedMessage.Command && m.CollarNumber == receivedMessage.CollarNumber && m.ExtendedData == receivedMessage.ExtendedData && m.Index == receivedMessage.Index);
						if (msg != null)
						{
                            logger.Debug($"ack message {msg.MessageId} received");

							var returnValue = byte.Parse(values.First(v => v.Key == "Return").Value);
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
                                if (ba.MessagesToSend.Count>0)
                                logger.Debug($"message {ba.MessagesToSend[0]?.MessageId} sent for ack");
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
								BLEModels.Packet.FileDescriptorType FileType = (BLEModels.Packet.FileDescriptorType)Enum.Parse(typeof(BLEModels.Packet.FileDescriptorType), (values.First(v => v.Key == "FileType").Value));
								byte VersionMayor = byte.Parse(values.First(v => v.Key == "VersionMayor").Value);
								byte VersionMinor = byte.Parse(values.First(v => v.Key == "VersionMinor").Value);
								byte VersionBuild = byte.Parse(values.First(v => v.Key == "VersionBuild").Value);
								byte VersionRevision = byte.Parse(values.First(v => v.Key == "VersionRevision").Value);
								string fullfilename = _downloadFileService.BuildFileName(FileType, VersionMayor, VersionMinor, VersionBuild, VersionRevision);
								string path = _downloadFileService.BuildFilePath(FileType.ToString(), fullfilename);

								FileInfo f = new FileInfo(path);
								if (Directory.Exists(f.DirectoryName))
								{
									DirectoryInfo dir = new DirectoryInfo(f.DirectoryName);
									FileInfo fi = dir.GetFiles().OrderByDescending(c => c.CreationTime).FirstOrDefault();
									if (fi != null && fi.FullName != path)
									{
										//Base has an outdated version of the file, so should download a new one
										BLEModels.ConnectedBaseDevice ba = connectedBases.FirstOrDefault(d => d.HWId == uint.Parse(HWId));
										Task.Run(async () =>
										{
											await SendDownloadFileAsync(ba, fi.FullName);
										});
									}
								}
								break;
                            case (byte)BLEModels.Packet.PacketType.BaseStatus:
								BaseStatus bas = ParseBaseStatus(HWId, values);
								MessagingCenter.Send<IBaseComService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), bas);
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
								CollarStatus bs = ParseConnectionInfo(HWId, values);
                                if (bs != null)
                                MessagingCenter.Send<IBaseComService, CollarStatus>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString(), bs);
								break;
							case (byte)BLEModels.Packet.PacketType.CollarStatus:
								CollarStatus cs = ParseCollarStatus(HWId, values, out BaseStatus bas);
								MessagingCenter.Send<IBaseComService, CollarStatus>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString(), cs);
								MessagingCenter.Send<IBaseComService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), bas);
								break;
							case (byte)BLEModels.Packet.PacketType.GpsPoint:
								GPSPoint point = ParseGPSPoint(HWId, values);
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
				logger.Error("BaseComService.Listen - HandleMessages: " + e.Message);
			}
		}
	}
}
