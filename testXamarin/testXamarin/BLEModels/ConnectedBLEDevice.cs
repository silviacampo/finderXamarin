using System;
using System.Collections.Generic;
using testXamarin.BLEModels.Packet;

namespace testXamarin.BLEModels
{
    public class ConnectedBLEDevice: ConnectedBaseDevice
    {
		public GattCharacteristic ReceivingGC { get; set; }
		public GattCharacteristic SendingGC { get; set; }
		public IDisposable WhenconnectedSubscribe { get; set; }
		public IDisposable WhendisconnectedSubscribe { get; set; }
		public IDisposable WhenanycharacteristicdiscoveredSubscribe { get; set; }

		public void Remove() {
			WhenanycharacteristicdiscoveredSubscribe.Dispose();
			WhenconnectedSubscribe.Dispose();
			WhendisconnectedSubscribe.Dispose();
            if (ReceivingGC != null && !((System.Reactive.Disposables.StableCompositeDisposable)ReceivingGC.RegisterandnotifySubscribe).IsDisposed) {
                ReceivingGC.RegisterandnotifySubscribe.Dispose();
            }

            if (SendingGC != null && !((System.Reactive.Disposables.StableCompositeDisposable)SendingGC.RegisterandnotifySubscribe).IsDisposed)
            {
                SendingGC.RegisterandnotifySubscribe.Dispose();
            }                
		}		
	}
}
