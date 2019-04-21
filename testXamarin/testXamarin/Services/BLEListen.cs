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
					byte addr = BLEModels.Packet.Packet.DeserializeAndValidate(obj.Data).GetCollar();
					UpdateLastMessage(uint.Parse(HWId), addr);
					HandleMessages(obj.Data, HWId);
				});
			}
		}
	}
}
