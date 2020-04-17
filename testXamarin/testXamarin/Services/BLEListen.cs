using System;
using Plugin.BluetoothLE;

namespace testXamarin.Services
{
	public partial class BLEService : BaseComService, IBLEService
	{
		private void Listen(BLEModels.GattCharacteristic gc, string HWId)
		{
			if (gc.Characteristic.CanNotify())
			{
				gc.RegisterandnotifySubscribe = gc.Characteristic.RegisterAndNotify(true).Subscribe(obj =>
				{
                    var pq = BLEModels.Packet.Packet.DeserializeAndValidate(obj.Data);
                    byte addr = pq.GetCollar();
                    logger.Info($"device: '{HWId}' - message: '{Newtonsoft.Json.JsonConvert.SerializeObject(pq)}' - bytes: '{BitConverter.ToString(new byte[0])}' has been received from ble");
                    UpdateLastMessage(uint.Parse(HWId), addr);
					HandleMessages(obj.Data, HWId);
				});
			}
		}
	}
}
