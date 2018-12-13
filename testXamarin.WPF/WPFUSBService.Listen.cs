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
				List<Tuple<string, string>> values = pq.GetValues();
				byte addr = pq.GetCollar();
				if (addr == 0)
				{
					//base name
					switch ((byte)pq.Header.Command)
					{
						case (byte)BLEModels.Packet.PacketType.UnitName:
							string name = values.First(v => v.Item1 == "Name").Item2.Trim(new char[] { (char)0 }); ;
							var b = bases.FirstOrDefault(c => c.HWId == name);
							if (b != null)
							{
								ba.HWId = b.HWId;
								Task.Run(async () => { await SendCollarsAsync(ba, collars); });
							}
							break;
						case (byte)BLEModels.Packet.PacketType.ConnectionInfo:
							string unitid = values.First(v => v.Item1 == "UnitId").Item2;
							var hwid = int.Parse(unitid);
							var b2 = bases.FirstOrDefault(c => c.HWId == unitid);
							if (b2 != null)
							{
								ba.HWId = b2.HWId;
								Task.Run(async () => { await SendCollarsAsync(ba, collars); });
							}
							break;
						default:
							break;
					}
				}
				UpdateLastMessage(ba.HWId);
				HandleMessages(message, ba.HWId);
                BLEModels.Packet.Packet.GetFirstMessage(bufferReceiving, out message, out bufferReceiving);
            }
        }
	}
}
