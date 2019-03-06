using System.IO;
using System.Threading;
using testXamarin.BLEModels;

namespace testXamarin.MacOS
{
	public class ConnectedUSBDevice : ConnectedBaseDevice
	{
		public string PortPath { get; set; } // /dev/tty/X
		public FileStream SerialStream { get; set; }
		public SemaphoreSlim Semaphore = new SemaphoreSlim(1, 1);
		public SemaphoreSlim RWSemaphore = new SemaphoreSlim(1, 1);
	}
}
