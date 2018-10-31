namespace testXamarin.BLEModels
{
    public class ConnectedBLEDevice
    {
		public string Name { get; set; }

		public GattCharacteristic ReceivingGC { get; set; }
		public GattCharacteristic SendingGC { get; set; }
	}
}
