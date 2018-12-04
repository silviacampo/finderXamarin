using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using testXamarin.BLEModels.Packet;

namespace testXamarinNetFramework
{
	public class ConnectedUSBDevice
	{
		public string HWId { get; set; }
		public string PortName { get; set; }
		public SerialPort SerialPort { get; set; }
		public SemaphoreSlim Semaphore = new SemaphoreSlim(1, 1);

		public List<MessageToBase> MessagesToSend { get; set; }
	}
}
