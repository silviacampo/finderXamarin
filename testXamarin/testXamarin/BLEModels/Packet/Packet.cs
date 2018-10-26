using System;
using System.Collections.Generic;
using System.Text;

namespace testXamarin.BLEModels.Packet
{
    class Packet
    {
		PacketType Type { get; set; }
		Object Data { get; set; }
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
