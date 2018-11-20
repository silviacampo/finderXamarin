using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace testXamarin.BLEModels.Packet
{
    public class PacketHelper
    {
		public delegate Task<bool> SendData(byte[] input);

		public static byte[] BuildCollar(Collar collar)
		{
			object data = new InitCollarStruct
			{
				CollarNumber = collar.CollarNumber,
				UnitId = collar.HWId,
				Hash = 0
			};
			byte[] bytes = BuildPacket(PacketType.InitCollar, data);
			return bytes;
		}

		private static byte[] BuildQuery(PacketType type, byte collarNumber)
		{
			object data = new BLEModels.Packet.QueryStruct
			{
				CollarNumber = collarNumber,
				Command = (byte)type
			};

			byte[] bytes = BuildPacket(PacketType.Query, data);
			return bytes; 
			
		}

		private static byte[] BuildPacket(PacketType type, object data)
		{
			Packet p = new Packet(type)
			{
				Data = data
			};
			byte[] bytes = p.Serialize();
			return bytes;
		}
	}
}
