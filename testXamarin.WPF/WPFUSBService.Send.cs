using System;
using System.Text;
using System.Threading.Tasks;
using testXamarin.Services;

namespace testXamarin.WPF
{
	public partial class WPFUSBService : BaseComService, IUSBService
	{
		protected override async Task WriteMessageAsync(BLEModels.ConnectedBaseDevice d)
		{
			ConnectedUSBDevice device = (ConnectedUSBDevice)d;
			if (!device.SerialPort.IsOpen)
				device.SerialPort.Open();
			if (device.SerialPort.IsOpen)
			{
				if (device.MessagesToSend.Count > 0)
				{
					try
					{
						byte[] input = device.MessagesToSend[0].Bytes;
						await device.Semaphore.WaitAsync();
						int offset = 0;
						int count = input.Length;
						device.SerialPort.Write(input, offset, count);
                        logger.Info($"device: '{device.PortName}/{device.HWId}' - message: '{Newtonsoft.Json.JsonConvert.SerializeObject(device.MessagesToSend[0])}' - bytes: '{BitConverter.ToString(input)}' has been sent to serial port");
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
