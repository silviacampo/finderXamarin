using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace testXamarin.BLEModels.Packet
{
    class PacketHelper
    {
		public delegate Task<bool> SendData(byte[] input);

		public async Task SendCollarsAsync(List<Collar> b, SendData handler)
		{
			Console.WriteLine($"Sending collars");
			foreach (Collar collar in b)
			{
				object data = new InitCollarStruct
				{
					CollarNumber = collar.CollarNumber,
					UnitId = collar.HWId,
					Hash = 0
				};
				await SendPacketAsync(PacketType.InitCollar, data, handler);
			}
			Console.WriteLine($"Collars sent");
		}

		private async Task SendQueryAsync(PacketType type, byte collarNumber, SendData handler)
		{
			Console.WriteLine($"Sending query");
			object data = new BLEModels.Packet.QueryStruct
			{
				CollarNumber = collarNumber,
				Command = (byte)type
			};

			await SendPacketAsync(PacketType.Query, data, handler);
			Console.WriteLine($"Query sent");
		}

		private async Task SendPacketAsync(PacketType type, object data, SendData handler)
		{
			Packet p = new Packet(type)
			{
				Data = data
			};
			byte[] bytes = p.Serialize();
			await handler(bytes);
		}
	}
}
