using System.Runtime.InteropServices;

namespace testXamarin.BLEModels.Packet
{
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct FileDataStruct
	{
		public byte[] SequencialData;     //16 bytes. If shorter, pad with "0x00". Will be trimmed using fileLengh
	}
}
