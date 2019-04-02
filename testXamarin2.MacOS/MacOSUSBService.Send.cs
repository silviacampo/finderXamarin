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
			if (device.SerialStream == null) {
                device.SerialStream = new USBFileStream(device.PortPath, FileMode.Open, FileAccess.Write, FileShare.ReadWrite);
                device.SerialStream.AllowClose = false;
            }
                

			if (device.SerialStream != null)
			{
				if (device.MessagesToSend.Count > 0)
				{
					try
					{
						byte[] input = device.MessagesToSend[0].Bytes;
						await device.Semaphore.WaitAsync();
						
						using (BinaryWriter sw = new BinaryWriter(device.SerialStream))
						{
							sw.Write(input);
						}
						logger.Debug("data '{0}' has been sent to serial port", Newtonsoft.Json.JsonConvert.SerializeObject(input));
					}
					catch (Exception ex)
					{
						logger.Error(ex.Message);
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
