using System;
using System.IO;
using System.Threading.Tasks;
using testXamarin.Services;

namespace testXamarin.MacOS
{
	public partial class MacOSUSBService : BaseComService, IUSBService
	{
		protected override async Task WriteMessageAsync(BLEModels.ConnectedBaseDevice d)
		{
			ConnectedUSBDevice device = (ConnectedUSBDevice)d;
			if (device.SerialStream == null)
				device.SerialStream = new FileStream(device.PortPath, FileMode.Open, FileAccess.ReadWrite);

			if (device.SerialStream != null)
			{
				if (device.MessagesToSend.Count > 0)
				{
					try
					{
						byte[] input = device.MessagesToSend[0].Bytes;
						await device.Semaphore.WaitAsync();
						//await device.RWSemaphore.WaitAsync();
						//int offset = 0;
						//int count = input.Length;
						//device.SerialPort.Write(input, offset, count);
						using (StreamWriter sw = new StreamWriter(device.SerialStream))
						{
							sw.Write(input);
						}
						Console.WriteLine("data '{0}' has been sent to serial port", input);
					}
					catch (Exception ex)
					{
						Console.WriteLine(ex.Message);
					}
					finally
					{
						device.RWSemaphore.Release();
						device.Semaphore.Release();
					}
					device.MessagesToSend[0].Attempt++;
					device.LastMessageSent = DateTime.Now;
				}
			}
		}
	}
}
