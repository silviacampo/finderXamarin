using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using testXamarin.BLEModels;
using testXamarin.BLEModels.Packet;

namespace testXamarinUSB
{
	public class ConnectedUSBDevice : ConnectedBaseDevice
	{
		public string PortName { get; set; }
		public SerialPort SerialPort { get; set; }
		public SemaphoreSlim Semaphore = new SemaphoreSlim(1, 1);
	}
}
