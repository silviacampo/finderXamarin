using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Threading.Tasks;
using testXamarin.Services;

namespace testXamarin.WPF
{
	public partial class WPFUSBService : BaseComService, IUSBService
	{
		private void SerialPortDataReceived(object sender, SerialDataReceivedEventArgs e)
		{
			SerialPort sp = (SerialPort)sender;
			int size = sp.BytesToRead;
			int offset;
			if (bufferReceiving == null)
			{
				offset = 0;
				bufferReceiving = new byte[size];				
			}
			else {
				offset = bufferReceiving.Length;
				Array.Resize(ref bufferReceiving, bufferReceiving.Length + size);
			}
			sp.Read(bufferReceiving, offset, size);

			ConnectedUSBDevice ba = (ConnectedUSBDevice)connectedBases.FirstOrDefault(d => ((ConnectedUSBDevice)d).PortName == sp.PortName);
			
			BLEModels.Packet.Packet.GetFirstMessage(bufferReceiving, out byte[] message, out bufferReceiving);
			while (message.Count() > 0) {
				var pq = BLEModels.Packet.Packet.DeserializeAndValidate(message);                
                Dictionary<string, string> values = pq.GetValues();
				byte addr = pq.GetCollar();
				if (addr == 0)
				{
					//base name
					switch ((byte)pq.Header.Command)
					{
						case (byte)BLEModels.Packet.PacketType.ConnectionInfo:
							string unitid = values.First(v => v.Key == "UnitId").Value;
							var hwid = uint.Parse(unitid);
							var b2 = bases.FirstOrDefault(c => c.HWId == hwid);
							if (b2 != null)
							{
								ba.HWId = hwid;
								//Base is connected
								BroadcastBaseConnectionStatus(b2.HWId, true);

								Task.Run(async () => {
									await SendHoldMessagesAsync(holdMessagesFlag);
									await SendCollarsAsync(ba, collars);
									await SendGetFileLastVersion(ba);
								});
							}
							break;
						default:
							break;
					}
				}
                logger.Info($"device: '{sp.PortName}/{ba.HWId}' - message: '{Newtonsoft.Json.JsonConvert.SerializeObject(pq)}' - bytes: '{BitConverter.ToString(message)}' has been received from serial port");
                UpdateLastMessage(ba.HWId, addr);
				HandleMessages(message, ba.HWId.ToString());
                BLEModels.Packet.Packet.GetFirstMessage(bufferReceiving, out message, out bufferReceiving);
            }
        }
	}
}
