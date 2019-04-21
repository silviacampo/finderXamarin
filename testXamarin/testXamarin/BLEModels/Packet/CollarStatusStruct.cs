using System;
using System.Runtime.InteropServices;

namespace testXamarin.BLEModels.Packet
{
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct CollarStatusStruct
	{
		public byte LoraCollarPower;
		public byte Flags;              //(1) Lora error, (0) Gps error
		public byte FailedLoraPackets;
		public byte FailedGpsLocks;
		public byte LoraPackets;
		public byte GpsLocks;
        public byte LoraBasePower;
        public byte BatVoltage;
		public byte CollarNumber;
		public byte GpsSeconds;
		public byte LoraSeconds;
		public byte reserved3;
	}
}
