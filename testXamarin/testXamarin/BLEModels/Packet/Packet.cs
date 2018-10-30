using System;
using System.Collections.Generic;
using System.Text;
using testXamarin.Packet;

namespace testXamarin.BLEModels.Packet
{
    class Packet<T> where T : struct
	{
		PacketType Type { get; set; }
		T Data { get; set; }

		public byte[] SerializePayload()
		{
			return DataConverter.Serialize<T>(Data);
		}
		public void DeserializePayload(byte[] b)
		{
			Data = DataConverter.Deserialize<T>(b);
		}
	}
	public enum PacketType : byte
	{
		None = 0,
		ConnectionInfo = 1,
		InitCollar = 2,
		GpsCount = 3,
		GpsPoint = 4,
		CollarStatus = 5,
		BaseStatus = 6,
		SendFile = 7,
		FileData = 8,
		Query = 9,
		Acknowledge = 10,
		CollarMode = 11,
		PacketReceived = 12,
		Loopback = 13,
		LastCommand,      //This should always be the last command. Do not use. Only for validation
	}
}
