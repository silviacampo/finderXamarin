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
					UpdateLastMessage(HWId);
					HandleMessages(obj.Data, HWId);
				});
			}
		}
	}
}
