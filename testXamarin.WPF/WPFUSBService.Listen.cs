using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using testXamarin.Models;
using testXamarin.Services;
using testXamarinUSB;
using Xamarin.Forms;

namespace testXamarin.WPF
{
	public partial class WPFUSBService : BaseComService, IUSBService
	{
		private void SerialPortDataReceived(object sender, SerialDataReceivedEventArgs e)
		{
			SerialPort sp = (SerialPort)sender;
			int size = sp.BytesToRead;
			var bytes = new byte[size];
			sp.Read(bytes, 0, bytes.Length);
            ConnectedUSBDevice ba = (ConnectedUSBDevice)connectedBases.FirstOrDefault(d => ((ConnectedUSBDevice)d).PortName == sp.PortName);
			var pq = BLEModels.Packet.Packet.DeserializeAndValidate(bytes);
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
			HandleMessages(bytes, ba.HWId);

		}

	}
}
