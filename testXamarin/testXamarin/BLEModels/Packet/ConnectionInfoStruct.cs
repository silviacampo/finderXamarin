using System.Runtime.InteropServices;

namespace testXamarin.BLEModels.Packet
{
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct ConnectionInfoStruct
	{
		public uint UnitId;				//HWId
		public byte CollarNumber;       //"0" is base, "255" means all
		public byte reserved1;
		public byte reserved2;
		public byte reserved3;
	}
}
