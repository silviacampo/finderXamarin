using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using testXamarin.Services;
using Windows.Storage.Streams;

namespace testXamarin.UWP
{
	public partial class UWPUSBService : BaseComService, IUSBService
	{
		DataWriter dataWriteObject = null;

		protected override async Task WriteMessageAsync(BLEModels.ConnectedBaseDevice d)
		{
			ConnectedUSBDevice device = (ConnectedUSBDevice)d;
			if (device.MessagesToSend.Count > 0)
			{
				try
				{
					byte[] input = device.MessagesToSend[0].Bytes;
					await device.Semaphore.WaitAsync();
					//int offset = 0;
					//int count = input.Length;
					if (device.SerialDevice != null)
					{
						dataWriteObject = new DataWriter(device.SerialDevice.OutputStream);
						dataWriteObject.WriteBytes(input);
						// Launch an async task to complete the write operation
						UInt32 bytesWritten = await dataWriteObject.StoreAsync().AsTask();
					}
					//device.SerialDevice.Write(input, offset, count);
					Console.WriteLine("data '{0}' has been sent to serial port", input);
				}
				catch (Exception ex)
				{
					Console.WriteLine(ex.Message);
				}
				finally
				{
					// Cleanup once complete
					if (dataWriteObject != null)
					{
						dataWriteObject.DetachStream();
						dataWriteObject = null;
					}
					device.Semaphore.Release();
				}
				device.MessagesToSend[0].Attempt++;
				device.LastMessageSent = DateTime.Now;
			}
		}
	}
}
