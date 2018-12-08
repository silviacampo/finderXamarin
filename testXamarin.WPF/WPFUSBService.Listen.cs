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
			ConnectedUSBDevice ba = new ConnectedUSBDevice();
			foreach (var d in connectedBases)
			{
				if (((ConnectedUSBDevice)d).PortName == sp.PortName)
				{
					ba = (ConnectedUSBDevice)d;
					break;
				}
			}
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
					default:
						break;
				}
			}
			UpdateLastMessage(ba.HWId);
			HandleMessages(bytes, ba.HWId);

		}

	}
}
