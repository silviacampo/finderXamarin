using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System.IO;

namespace testXamarin.Services
{
	public partial class BaseComService : IBaseComService
	{
		protected async Task SendCollarsAsync(BLEModels.ConnectedBaseDevice dev, List<BLEModels.Collar> collars)
		{
            logger.Debug($"Sending collars");
			foreach (BLEModels.Collar collar in collars)
			{
				byte[] bytes = BLEModels.Packet.PacketHelper.BuildCollar(collar);
				var msg = new BLEModels.Packet.MessageToBase()
				{
					Bytes = bytes,
					Command = (byte)BLEModels.Packet.PacketType.InitCollar,
					CollarNumber = collar.CollarNumber,
					ExtendedData = 0,
					Index = 0
				};
				await QueueMessageAsync(dev, msg);
			}
            logger.Debug($"Collars sent");
		}

		private async Task SendSwitchModeAsync(Models.ConfigMode config)
		{
			foreach (BLEModels.ConnectedBaseDevice dev in connectedBases.Where(c => !string.IsNullOrEmpty(c.HWId)))
			{
				var msg = new BLEModels.Packet.MessageToBase()
				{
					Bytes = config.Config,
					Command = (byte)BLEModels.Packet.PacketType.SwitchMode,
					CollarNumber = config.CollarNumber,
					ExtendedData = 0,
					Index = 0
				};
				await QueueMessageAsync(dev, msg);
			}
		}

		protected async Task SendModeAsync(BLEModels.ConnectedBaseDevice dev, BLEModels.Collar collar, byte GpsPeriod, byte GpsDuration, byte NewBandwidth, byte NewSpreadFactor, byte BaseTimeout, byte NewFrequency, byte NoInternet)
		{
            logger.Debug($"Sending mode");
			byte[] bytes = BLEModels.Packet.PacketHelper.BuildMode(collar.CollarNumber, GpsPeriod, GpsDuration, NewBandwidth, NewSpreadFactor, BaseTimeout, NewFrequency, NoInternet);
			var msg = new BLEModels.Packet.MessageToBase()
			{
				Bytes = bytes,
				Command = (byte)BLEModels.Packet.PacketType.SwitchMode,
				CollarNumber = collar.CollarNumber,
				ExtendedData = 0,
				Index = 0
			};
			await QueueMessageAsync(dev, msg);

            logger.Debug($"mode sent");
		}

		protected async Task SendDownloadFileAsync(BLEModels.ConnectedBaseDevice dev, string path)
		{
            logger.Debug($"Sending file");
			string[] pathParts = path.Split(Path.DirectorySeparatorChar);
			var type = pathParts[pathParts.Length - 2];
			BLEModels.Packet.FileDescriptorType fileDescriptor = (BLEModels.Packet.FileDescriptorType)byte.Parse(type);

			List<BLEModels.Packet.MessageToBase> listBytes = BLEModels.Packet.PacketHelper.BuildFile(path, fileDescriptor);
			if (dev != null)
			{
				foreach (BLEModels.Packet.MessageToBase msg in listBytes)
				{
					await QueueMessageAsync(dev, msg);
				}
			}
			else
			{
				foreach (BLEModels.ConnectedBaseDevice d in connectedBases.Where(c => !string.IsNullOrEmpty(c.HWId)))
				{
					foreach (BLEModels.Packet.MessageToBase msg in listBytes)
					{
						await QueueMessageAsync(d, msg);
					}
				}
			}
            logger.Debug($"file sent");
		}

		protected async Task SendRequest(BLEModels.ConnectedBaseDevice d, List<BLEModels.Collar> b, byte command, byte param1, byte param2)
		{
			logger.Debug($"Sending Request");
			foreach (BLEModels.Collar collar in b)
			{
				byte[] bytes = BLEModels.Packet.PacketHelper.BuildQuery((BLEModels.Packet.PacketType)command, collar.CollarNumber, param1, param2);
				var msg = new BLEModels.Packet.MessageToBase()
				{
					Bytes = bytes,
					Command = (byte)BLEModels.Packet.PacketType.Query,
					CollarNumber = collar.CollarNumber,
					ExtendedData = command,
					Index = 0
				};
				await QueueMessageAsync(d, msg);
				logger.Debug($"Request sent");
			}
		}

		protected async Task SendGetName(BLEModels.ConnectedBaseDevice device)
		{
			logger.Debug($"Sending GetName");
			byte[] bytes = BLEModels.Packet.PacketHelper.BuildQuery(BLEModels.Packet.PacketType.ConnectionInfo, 0, 0, 0);
			var msg = new BLEModels.Packet.MessageToBase()
			{
				Bytes = bytes,
				Command = (byte)BLEModels.Packet.PacketType.ConnectionInfo,
				CollarNumber = 0,
				ExtendedData = 0,
				Index = 0
			};
			await QueueMessageAsync(device, msg);
			logger.Debug($"GetName sent");
		}

		protected async Task SendGetFileLastVersion(BLEModels.ConnectedBaseDevice device)
		{
			logger.Debug($"Sending GetFileLastVersion");
			foreach (BLEModels.Packet.FileDescriptorType type in Enum.GetValues(typeof(BLEModels.Packet.FileDescriptorType)))
			{
				if (!(type == BLEModels.Packet.FileDescriptorType.None || type == BLEModels.Packet.FileDescriptorType.LastFile))
				{
					byte[] bytes = BLEModels.Packet.PacketHelper.BuildQuery(BLEModels.Packet.PacketType.FileVersion, 0, (byte)type, 0);
					var msg = new BLEModels.Packet.MessageToBase()
					{
						Bytes = bytes,
						Command = (byte)BLEModels.Packet.PacketType.FileVersion,
						CollarNumber = 0,
						ExtendedData = (byte)type,
						Index = 0
					};
					await QueueMessageAsync(device, msg);
				}
			}
			logger.Debug($"GetFileLastVersion sent");
		}

		protected async Task SendHoldMessagesAsync(bool hold)
		{
            byte[] bytes = BLEModels.Packet.PacketHelper.BuildMode(0, 0, 0, 0, 0, 0, 0, hold ? (byte)1 : (byte)0);

            var msg = new BLEModels.Packet.MessageToBase()
            {
                Bytes = bytes,
                Command = (byte)BLEModels.Packet.PacketType.SwitchMode,
                CollarNumber = 0,
                ExtendedData = 0,
                Index = 0
            };
            foreach (BLEModels.ConnectedBaseDevice dev in connectedBases.Where(c => !string.IsNullOrEmpty(c.HWId)))
			{
                await QueueMessageAsync(dev, msg);
			}
		}

		private async Task QueueMessageAsync(BLEModels.ConnectedBaseDevice device, BLEModels.Packet.MessageToBase msg)
		{
			int maxMessageId = 0;
			if (device.MessagesToSend.Count > 0)
				maxMessageId = device.MessagesToSend.Max(t => t.MessageId);
			if (maxMessageId == int.MaxValue)
			{
				maxMessageId = 0;
			}
			msg.MessageId = maxMessageId + 1;
			device.MessagesToSend.Add(msg);
            logger.Debug($"message {msg.MessageId} command {msg.Command}  queued");
            logger.Debug($"{device.MessagesToSend.Count} messages in queue");
			if (device.MessagesToSend.Count == 1)
			{
				await WriteMessageAsync(device);
                logger.Debug($"message {msg.MessageId} command {msg.Command} sent for only one message in queue");
                logger.Debug($"{device.MessagesToSend.Count} messages in queue");
			}
		}

		protected virtual Task WriteMessageAsync(BLEModels.ConnectedBaseDevice d)
		{
			throw new NotImplementedException();
		}
	}
}
