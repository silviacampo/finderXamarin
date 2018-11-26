using System;
using System.Collections.Generic;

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

		public List<MessageToSend> MessagesToSend { get; set; }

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

	public class MessageToSend {
		public int MessageId { get; set; }		
		public byte Command { get; set; }
		public byte CollarNumber { get; set; }
		public byte Return { get; set; }
		public byte ExtendedData { get; set; }
		public uint Index { get; set; }
		public byte[] Bytes { get; set; }
	}
}
