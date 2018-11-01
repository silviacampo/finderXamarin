using System;

namespace testXamarin.BLEModels
{
    public class ConnectedBLEDevice
    {
		public string Name { get; set; }

		public GattCharacteristic ReceivingGC { get; set; }
		public GattCharacteristic SendingGC { get; set; }
		public IDisposable whenconnectedSubscribe { get; set; }
		public IDisposable whendisconnectedSubscribe { get; set; }
		public IDisposable whenanycharacteristicdiscoveredSubscribe { get; set; }

		public void Remove() {
			/*whenanycharacteristicdiscoveredSubscribe?.Dispose();
			whenconnectedSubscribe?.Dispose();
			whendisconnectedSubscribe?.Dispose();
            if (ReceivingGC.registerandnotifySubscribe != null)
			    ReceivingGC.registerandnotifySubscribe?.Dispose();
            if (SendingGC.registerandnotifySubscribe != null)
                SendingGC.registerandnotifySubscribe?.Dispose();*/
		}
	}
}
