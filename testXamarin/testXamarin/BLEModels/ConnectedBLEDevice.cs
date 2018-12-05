using System;
using System.Collections.Generic;
using testXamarin.BLEModels.Packet;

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

		public List<MessageToBase> MessagesToSend { get; set; }
		public DateTime LastMessageSent { get; set; }

		public void Remove() {
			WhenanycharacteristicdiscoveredSubscribe?.Dispose();
			WhenconnectedSubscribe?.Dispose();
			WhendisconnectedSubscribe?.Dispose();
            if (ReceivingGC != null)
			    ReceivingGC.RegisterandnotifySubscribe?.Dispose();
            if (SendingGC != null)
                SendingGC.RegisterandnotifySubscribe?.Dispose();
		}		
	}


}
