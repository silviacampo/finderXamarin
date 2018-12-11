using System.IO.Ports;
using System.Threading;
using testXamarin.BLEModels;

namespace testXamarin.UWP
{
	public class ConnectedUSBDevice : ConnectedBaseDevice
	{
		public string PortName { get; set; }
		public SerialPort SerialPort { get; set; }
		public SemaphoreSlim Semaphore = new SemaphoreSlim(1, 1);
	}
}
