using System;
using System.Threading.Tasks;
using testXamarin.Services;

namespace testXamarin.MacOS
{
	public partial class MacOSUSBService : BaseComService, IUSBService
	{
		protected override async Task WriteMessageAsync(BLEModels.ConnectedBaseDevice d)
		{
			ConnectedUSBDevice device = (ConnectedUSBDevice)d;
	//		if (!device.SerialPort.IsOpen)
	//			device.SerialPort.Open();
	//		if (device.SerialPort.IsOpen)
			{
				if (device.MessagesToSend.Count > 0)
				{
					try
					{
						byte[] input = device.MessagesToSend[0].Bytes;
						await device.Semaphore.WaitAsync();
						int offset = 0;
						int count = input.Length;
	//					device.SerialPort.Write(input, offset, count);
						Console.WriteLine("data '{0}' has been sent to serial port", input);
					}
					catch (Exception ex)
					{
						Console.WriteLine(ex.Message);
					}
					finally
					{
						device.Semaphore.Release();
					}
					device.MessagesToSend[0].Attempt++;
					device.LastMessageSent = DateTime.Now;
				}
			}
		}
	}
}
