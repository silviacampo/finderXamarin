using System.Runtime.InteropServices;

namespace testXamarin.BLEModels.Packet
{
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct PacketReceivedStruct
	{
		public byte Command;
		public byte Rssi;
        public byte Flags;          //BLE Conencted (b0), BLE Disconnected (b1), Indication timeout (b2), USB Conencted (b3), 
                                    //USB Disconnected (b4), USB DFU mode (b5)
        public byte Connection;
	}
}
