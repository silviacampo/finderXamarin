using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using testXamarin.Services;

namespace testXamarin.WPF
{
	public partial class WPFUSBService : IUSBService
	{
		private void SerialPortDataReceived(object sender, SerialDataReceivedEventArgs e)
		{
			SerialPort sp = (SerialPort)sender;
			int size = sp.BytesToRead;
			var bytes = new byte[size];
			sp.Read(bytes, 0, bytes.Length);
			var pq = BLEModels.Packet.Packet.DeserializeAndValidate(bytes);
			List<Tuple<string, string>> values = pq.GetValues();
			byte addr = pq.GetCollar();
			if (addr == 0)
			{
				//base info
				switch ((byte)pq.Header.Command)
				{
					case (byte)BLEModels.Packet.PacketType.UnitName:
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
		}

	}
}
