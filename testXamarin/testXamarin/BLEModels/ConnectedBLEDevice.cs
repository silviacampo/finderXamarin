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
			WhenanycharacteristicdiscoveredSubscribe?.Dispose();
			WhenconnectedSubscribe?.Dispose();
			WhendisconnectedSubscribe?.Dispose();
            if (ReceivingGC != null) {
                try {
                    ReceivingGC.RegisterandnotifySubscribe?.Dispose();
                }
                catch (Exception e) {
                    
                }
            }

            if (SendingGC != null) {
                try
                {
                    SendingGC.RegisterandnotifySubscribe?.Dispose();
                }
                catch (Exception e)
                {

                }
            }                
		}		
	}
}
