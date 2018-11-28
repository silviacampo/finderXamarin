using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using testXamarin.Services;

namespace testXamarin.WPF
{
	public partial class WPFUSBService : IUSBService
	{
		private void SendGetName(ConnectedUSBDevice device)
		{
			byte[] bytes = BLEModels.Packet.PacketHelper.BuildQuery(BLEModels.Packet.PacketType.UnitName, 0, 0, 0);
			SendMessage(device, bytes, BLEModels.Packet.PacketType.UnitName, 0, 0);
		}

		private void SendRequest(ConnectedUSBDevice device, List<BLEModels.Collar> c, byte command, byte param1, byte param2)
		{
			foreach (BLEModels.Collar collar in c)
			{
				byte[] bytes = BLEModels.Packet.PacketHelper.BuildQuery((BLEModels.Packet.PacketType)command, collar.CollarNumber, param1, param2);
				SendMessage(device, bytes, (BLEModels.Packet.PacketType)command, collar.CollarNumber, 0);
			}
		}

		private void SendCollars(List<BLEModels.Collar> b, ConnectedUSBDevice device)
		{
			Console.WriteLine($"Sending collars");
			foreach (BLEModels.Collar collar in b)
			{
				byte[] bytes = BLEModels.Packet.PacketHelper.BuildCollar(collar);
				SendMessage(device, bytes, BLEModels.Packet.PacketType.InitCollar, collar.CollarNumber, 0);
			}
			Console.WriteLine($"Collars sent");
		}

		private void SendDownloadFile(string path)
		{
			Console.WriteLine($"Sending file");
			string[] pathParts = path.Split('/');
			var type = pathParts[pathParts.Length - 2];
			BLEModels.Packet.FileDescriptorType fileDescriptor = (BLEModels.Packet.FileDescriptorType)byte.Parse(type);

			List<BLEModels.Packet.MessageToBase> listBytes = BLEModels.Packet.PacketHelper.BuildFile(path, fileDescriptor);
			foreach (ConnectedUSBDevice d in devicesUSB)
			{
				foreach (BLEModels.Packet.MessageToBase msg in listBytes)
				{
					SendMessage(d, msg.Bytes, (BLEModels.Packet.PacketType)msg.Command, msg.CollarNumber, (byte)msg.Index);
				}
			}
			Console.WriteLine($"file sent");
		}

		private void SendMessage(ConnectedUSBDevice device, byte[] bytes, BLEModels.Packet.PacketType command, byte collarnumber, byte index)
		{
			device.MessagesToSend.Add(new BLEModels.Packet.MessageToBase()
			{
				MessageId = device.MessagesToSend.Count + 1,
				Bytes = bytes,
				Command = (byte)command,
				CollarNumber = collarnumber,
				Index = index
			});
			Console.WriteLine($"message {device.MessagesToSend.Count} queued");
			if (device.MessagesToSend.Count == 1)
			{
				Task.Run(async () =>
				{
					await SendDataAsync(device, bytes);
					Console.WriteLine($"message {device.MessagesToSend.Count} sent");
				});
			}
		}

		private async Task SendDataAsync(ConnectedUSBDevice device, byte[] input)
		{
			if (!device.SerialPort.IsOpen)
				device.SerialPort.Open();
			try
			{
				await device.Semaphore.WaitAsync();
				int offset = 0;
				int count = input.Length;
				device.SerialPort.Write(input, offset, count);
				Console.WriteLine("data '{0}' has been sent to serial port", input);
			}
			catch (Exception ex)
			{
				var test = ex.Message;
			}
			finally
			{
				device.Semaphore.Release();
			}

			
			
		}
	}
}
