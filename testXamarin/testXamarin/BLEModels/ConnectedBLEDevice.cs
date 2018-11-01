using System;

namespace testXamarin.BLEModels
{
    public class ConnectedBLEDevice
    {
		public string Name { get; set; }

		public GattCharacteristic ReceivingGC { get; set; }
		public GattCharacteristic SendingGC { get; set; }
		public IDisposable WhenconnectedSubscribe { get; set; }
		public IDisposable WhendisconnectedSubscribe { get; set; }
		public IDisposable WhenanycharacteristicdiscoveredSubscribe { get; set; }

		public void Remove() {
			WhenanycharacteristicdiscoveredSubscribe?.Dispose();
			WhenconnectedSubscribe?.Dispose();
			WhendisconnectedSubscribe?.Dispose();
            if (ReceivingGC != null)
			    ReceivingGC.registerandnotifySubscribe?.Dispose();
            if (SendingGC != null)
                SendingGC.registerandnotifySubscribe?.Dispose();
		}
	}
}
