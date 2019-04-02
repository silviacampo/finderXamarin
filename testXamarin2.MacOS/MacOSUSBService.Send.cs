using System;
using System.IO;
using System.Threading.Tasks;
using testXamarin.Services;
using System.Text;

namespace testXamarin.MacOS
{
	public partial class MacOSUSBService : BaseComService, IUSBService
	{
		protected override async Task WriteMessageAsync(BLEModels.ConnectedBaseDevice d)
		{
			ConnectedUSBDevice device = (ConnectedUSBDevice)d;
			if (device.SerialStream == null) {
                device.SerialStream = new FileStream(device.PortPath, FileMode.Open, FileAccess.Write, FileShare.ReadWrite);
            }
                

			if (device.SerialStream != null)
			{
				if (device.MessagesToSend.Count > 0)
				{
					try
					{
						byte[] input = device.MessagesToSend[0].Bytes;
						await device.Semaphore.WaitAsync();
						
						using (BinaryWriter sw = new BinaryWriter(device.SerialStream, new UTF8Encoding(false,true),true))
						{
							sw.Write(input);
                            sw.Flush();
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
