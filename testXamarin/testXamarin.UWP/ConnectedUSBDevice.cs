using System.IO.Ports;
using System.Threading;
using testXamarin.BLEModels;
using Windows.Devices.SerialCommunication;

namespace testXamarin.UWP
{
	public class ConnectedUSBDevice : ConnectedBaseDevice
	{
		public string PortName { get; set; }
		public SerialDevice SerialDevice { get; set; }
		public bool ListenMustStop { get; set; }
		public SemaphoreSlim Semaphore = new SemaphoreSlim(1, 1);
	}
}
