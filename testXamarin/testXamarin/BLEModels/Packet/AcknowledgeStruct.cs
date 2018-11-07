using System.Runtime.InteropServices;

namespace testXamarin.BLEModels.Packet
{
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct AcknowledgeStruct
	{
		public byte Command;
		public byte Return;             //Must
		public byte CollarNumber;       //CollarNumber, "0" is base + 128 (wait for next query i.e. don't go to sleep)
		public byte ErrorNumber;        //Optional
		public uint Index;              //#GpsPoint or file index
	}
}
