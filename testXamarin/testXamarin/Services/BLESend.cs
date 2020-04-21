using System;
using System.Threading.Tasks;
using Plugin.BluetoothLE;

namespace testXamarin.Services
{
	public partial class BLEService : BaseComService, IBLEService
	{

		private void ListenReception(BLEModels.GattCharacteristic gc, string HWId)
		{
			if (gc.Characteristic.CanNotify())
			{
				gc.RegisterandnotifySubscribe = gc.Characteristic.RegisterAndNotify(true).Subscribe(obj =>
				{
                    var pq = BLEModels.Packet.Packet.DeserializeAndValidate(obj.Data);
                    byte addr = pq.GetCollar();
                    logger.Info($"device: '{HWId}' -ack message: '{Newtonsoft.Json.JsonConvert.SerializeObject(pq)}' - bytes: '{BitConverter.ToString(new byte[0])}' has been received from ble");
                    UpdateLastMessage(uint.Parse(HWId), addr);
					gc.ReleaseSemaphore();
				});
			}
		}

		protected override async Task WriteMessageAsync(BLEModels.ConnectedBaseDevice d)
		{
			BLEModels.ConnectedBLEDevice device = (BLEModels.ConnectedBLEDevice)d;
			if (device.SendingGC != null && device.SendingGC.Characteristic.CanWrite() && device.MessagesToSend.Count > 0)
			{
				await device.SendingGC.DoWrite(device.MessagesToSend[0].Bytes);
				device.MessagesToSend[0].Attempt++;
				device.LastMessageSent = DateTime.Now;
                logger.Info($"device: '{d.HWId}' - message: '{Newtonsoft.Json.JsonConvert.SerializeObject(device.MessagesToSend[0])}' - bytes: '{BitConverter.ToString(device.MessagesToSend[0].Bytes)}' has been sent to ble");
            }
		}
	}
}
