using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Plugin.BluetoothLE;

namespace testXamarin.Services
{
	public partial class BLEService : IBLEService
	{

		private async Task SendCollars(BLEModels.ConnectedBLEDevice device, List<BLEModels.Collar> b)
		{
			if (device.SendingGC.Characteristic.CanWrite())
			{
				Console.WriteLine($"Sending collars");
				foreach (BLEModels.Collar collar in b)
				{
					byte[] bytes = BLEModels.Packet.PacketHelper.BuildCollar(collar);
					await SendMessageAsync(device, bytes, BLEModels.Packet.PacketType.InitCollar, collar.CollarNumber, 0, 0);
				}
				Console.WriteLine($"Collars sent");
			}
		}

		private async Task SendDownloadFileAsync(string path)
		{
			Console.WriteLine($"Sending file");
			string[] pathParts = path.Split('/');
			var type = pathParts[pathParts.Length - 2];
			BLEModels.Packet.FileDescriptorType fileDescriptor = (BLEModels.Packet.FileDescriptorType)byte.Parse(type);

			List< BLEModels.Packet.MessageToBase> listBytes = BLEModels.Packet.PacketHelper.BuildFile(path, fileDescriptor);
			foreach (BLEModels.ConnectedBLEDevice d in devicesBLE)
			{
				BLEModels.GattCharacteristic gc = d.SendingGC;
				foreach (BLEModels.Packet.MessageToBase msg in listBytes)
				{
					await SendMessageAsync(d, msg.Bytes, (BLEModels.Packet.PacketType)msg.Command, msg.CollarNumber, (byte)msg.Index, msg.ExtendedData);
				}
			}
			Console.WriteLine($"file sent");
		}

		private async Task SendRequest(BLEModels.ConnectedBLEDevice d, List<BLEModels.Collar> b, byte command, byte param1, byte param2)
		{
			if (d.SendingGC.Characteristic.CanWrite())
			{
				foreach (BLEModels.Collar collar in b)
				{
					BLEModels.Packet.Packet p = new BLEModels.Packet.Packet(BLEModels.Packet.PacketType.Query)
					{
						Data = new BLEModels.Packet.QueryStruct
						{
							CollarNumber = collar.CollarNumber,
							Command = command,
							Param1 = param1,
							Param2 = param2
						}
					};
					byte[] bytes = p.Serialize();
					await SendMessageAsync(d, bytes, BLEModels.Packet.PacketType.Query, collar.CollarNumber, 0, command);
				}
			}
		}

		private async Task SendMessageAsync(BLEModels.ConnectedBLEDevice device, byte[] bytes, BLEModels.Packet.PacketType command, byte collarnumber, byte index, byte extendedData)
		{
			int maxMessageId = 0;
			if (device.MessagesToSend.Count > 0)
				maxMessageId = device.MessagesToSend.Max(t => t.MessageId);
			if (maxMessageId == int.MaxValue) {
				maxMessageId = 0;
			}
			int newMessageId = maxMessageId + 1;
			device.MessagesToSend.Add(new BLEModels.Packet.MessageToBase()
			{
				MessageId = newMessageId,
				Bytes = bytes,
				Command = (byte)command,
				CollarNumber = collarnumber,
				ExtendedData = extendedData,
				Index = index
			});
			Console.WriteLine($"message {newMessageId} command {command}  queued");
			if (device.MessagesToSend.Count == 1)
			{
				await WriteMessageAsync(device);
				Console.WriteLine($"message {newMessageId} command {command} sent for only one in queue");
			}
		}
		private async Task WriteMessageAsync(BLEModels.ConnectedBLEDevice device) {
			if (device.MessagesToSend.Count > 0)
			{
				await device.SendingGC.DoWrite(device.MessagesToSend[0].Bytes);
				device.MessagesToSend[0].Attempt++;
				device.LastMessageSent = DateTime.Now;
			}
		}
	}
}
