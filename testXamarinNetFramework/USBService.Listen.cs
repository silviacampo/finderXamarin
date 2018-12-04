using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using testXamarin.Models;
using testXamarin.Services;
using Xamarin.Forms;

namespace testXamarinNetFramework
{
	public partial class USBService : IUSBService
	{
		private static DateTime UnixTimestampToDateTime(string time)
		{
			double unixTime = double.Parse(time);
			DateTime unixStart = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
			long unixTimeStampInTicks = (long)(unixTime * TimeSpan.TicksPerSecond);
			return new DateTime(unixStart.Ticks + unixTimeStampInTicks, System.DateTimeKind.Utc);
		}

		private void SerialPortDataReceived(object sender, SerialDataReceivedEventArgs e)
		{
			SerialPort sp = (SerialPort)sender;
			int size = sp.BytesToRead;
			var bytes = new byte[size];
			sp.Read(bytes, 0, bytes.Length);
			var ba = devicesUSB.FirstOrDefault(b => b.SerialPort.PortName == sp.PortName);
			var HWId = ba.HWId;
			MessagingCenter.Send<IBaseComService, testXamarin.Models.Packet>(this, MessagingCenterService.Items.Packet.ToString(), new testXamarin.Models.Packet() { Data = bytes, HWId = HWId });
			var pq = testXamarin.BLEModels.Packet.Packet.DeserializeAndValidate(bytes);
			List<Tuple<string, string>> values = pq.GetValues();
			Console.WriteLine($"{pq.ToString()}");
			byte addr = pq.GetCollar();

			if (pq.Header.Command == testXamarin.BLEModels.Packet.PacketType.Acknowledge)
			{
				
				if (ba != null)
				{
					foreach (var msg in ba.MessagesToSend.OrderBy(m => m.MessageId))
					{
						if (msg.Command == byte.Parse(values.First(v => v.Item1 == "Command").Item2) &&
							msg.CollarNumber == byte.Parse(values.First(v => v.Item1 == "CollarNumber").Item2) &&
							msg.ExtendedData == byte.Parse(values.First(v => v.Item1 == "ExtendedData").Item2) &&
							msg.Index == uint.Parse(values.First(v => v.Item1 == "Index").Item2))
						{
							Console.WriteLine($"ack message {msg.MessageId} received");

							if (msg.Return != 0 && byte.Parse(values.First(v => v.Item1 == "Return").Item2) != 0)
							{
								ba.MessagesToSend.Remove(msg);
								Console.WriteLine($"message {msg.MessageId} dump");
								//signal to execute the next
								//m.MessageId +1
								var nextMsg = ba.MessagesToSend.FirstOrDefault(m => m.MessageId == (msg.MessageId + 1));
								if (nextMsg != null)
									Task.Run(async () =>
									{
										await SendDataAsync(ba, nextMsg.Bytes);
										Console.WriteLine($"message {nextMsg.MessageId} sent");
									});
								break;
							}

							msg.Return = byte.Parse(values.First(v => v.Item1 == "Return").Item2);
							if (msg.Return == 0)
							{
								//signal to execute the next
								//m.MessageId +1
								var nextMsg = ba.MessagesToSend.FirstOrDefault(m => m.MessageId == (msg.MessageId + 1));
								if (nextMsg != null)
									Task.Run(async () =>
									{
										await SendDataAsync(ba, nextMsg.Bytes);
										Console.WriteLine($"message {nextMsg.MessageId} sent");
									});
							}
							else
							{
								//signal to reexecute
								Task.Run(async () =>
								{
									await SendDataAsync(ba, msg.Bytes);
									Console.WriteLine($"message {msg.MessageId} sent");
								});
							}
							break;
						}
					}
					ba.MessagesToSend.RemoveAll(m => m.Return == 0);
				}
			}
			else
			{
				if (addr == 0)
				{
					//base name
					switch ((byte)pq.Header.Command)
					{
						case (byte)testXamarin.BLEModels.Packet.PacketType.UnitName:
							string name = values.First(v => v.Item1 == "Name").Item2.Trim(new char[] { (char)0 }); ;
							var b = bases.FirstOrDefault(c => c.HWId == name);
							if (b != null)
							{
								var p = devicesUSB.FirstOrDefault(v => v.PortName == sp.PortName);
								p.HWId = b.HWId;
								SendCollars(collars, p);
							}
							break;
						default:
							break;
					}
				}
				else {
					//collar info
					switch ((byte)pq.Header.Command)
					{
						case (byte)testXamarin.BLEModels.Packet.PacketType.ConnectionInfo:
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
						case (byte)testXamarin.BLEModels.Packet.PacketType.CollarStatus:
							string collarn = values.First(v => v.Item1 == "CollarNumber").Item2;
							var collarnumber = byte.Parse(collarn);
							var co = collars.Find(c => c.CollarNumber == collarnumber);
							co.IsGPSConnected = !bool.Parse(values.First(v => v.Item1 == "GpsFail").Item2);
							co.Radio = bool.Parse(values.First(v => v.Item1 == "LoraFail").Item2) ? 0 : 100;
							CollarStatus cs = new CollarStatus
							{
								CollarNumber = co.CollarNumber,
								BaseNumber = bases.FirstOrDefault(a => a.HWId == HWId).BaseNumber,
								IsConnected = true,
								ConnectedTo = "Me",
								IsGPSConnected = co.IsGPSConnected,
								Battery = 0,
								Radio = co.Radio
							};
							MessagingCenter.Send<IBaseComService, CollarStatus>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString(), cs);
							break;
						case (byte)testXamarin.BLEModels.Packet.PacketType.GpsPoint:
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

	}
}
