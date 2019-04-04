using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace testXamarin.BLEModels.Packet
{
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct InitCollarStruct
	{
		public ulong Hash;
		public uint UnitId;
		public byte CollarNumber;       //"0" is base, "255" means all
		public byte Remove;             //"0" is add, "1" is remove
		public byte Backup;             //"0" Base is master, "1" Base is backup
		public byte reserved3;
	}
}
