using System;
using System.Runtime.InteropServices;

namespace testXamarin.BLEModels.Packet
{
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct SendFileStruct
	{
		public uint FileLengh;
		public byte[] Name;     //8 chars. If shorter, pad with "0x00"
		public byte Function;   //Gps ephemeris, Gps update, Collar/base Lora update, Ble update, collar/base config                                                 
		public byte Operation;  //Opening, Closing, Checking, DoUpdate file
		public UInt16 CRC16;    //file CRC16 (valid on Closing, Checking, DoUpdate)
	}
}
