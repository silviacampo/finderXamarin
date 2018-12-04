using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using testXamarin.Services;

namespace testXamarinNetFramework
{
	public partial class USBService : IUSBService
	{
		private void SendGetName(ConnectedUSBDevice device)
		{
			byte[] bytes = testXamarin.BLEModels.Packet.PacketHelper.BuildQuery(testXamarin.BLEModels.Packet.PacketType.UnitName, 0, 0, 0);
			SendMessage(device, bytes, testXamarin.BLEModels.Packet.PacketType.UnitName, 0, 0, 0);
		}

		private void SendRequest(ConnectedUSBDevice device, List<testXamarin.BLEModels.Collar> c, byte command, byte param1, byte param2)
		{
			foreach (testXamarin.BLEModels.Collar collar in c)
			{
				byte[] bytes = testXamarin.BLEModels.Packet.PacketHelper.BuildQuery((testXamarin.BLEModels.Packet.PacketType)command, collar.CollarNumber, param1, param2);
				SendMessage(device, bytes, (testXamarin.BLEModels.Packet.PacketType)command, collar.CollarNumber, 0, command);
			}
		}

		private void SendCollars(List<testXamarin.BLEModels.Collar> b, ConnectedUSBDevice device)
		{
			Console.WriteLine($"Sending collars");
			foreach (testXamarin.BLEModels.Collar collar in b)
			{
				byte[] bytes = testXamarin.BLEModels.Packet.PacketHelper.BuildCollar(collar);
				SendMessage(device, bytes, testXamarin.BLEModels.Packet.PacketType.InitCollar, collar.CollarNumber, 0, 0);
			}
			Console.WriteLine($"Collars sent");
		}

		private void SendDownloadFile(string path)
		{
			Console.WriteLine($"Sending file");
			string[] pathParts = path.Split('/');
			var type = pathParts[pathParts.Length - 2];
			testXamarin.BLEModels.Packet.FileDescriptorType fileDescriptor = (testXamarin.BLEModels.Packet.FileDescriptorType)byte.Parse(type);

			List<testXamarin.BLEModels.Packet.MessageToBase> listBytes = testXamarin.BLEModels.Packet.PacketHelper.BuildFile(path, fileDescriptor);
			foreach (ConnectedUSBDevice d in devicesUSB)
			{
				foreach (testXamarin.BLEModels.Packet.MessageToBase msg in listBytes)
				{
					SendMessage(d, msg.Bytes, (testXamarin.BLEModels.Packet.PacketType)msg.Command, msg.CollarNumber, (byte)msg.Index, msg.ExtendedData);
				}
			}
			Console.WriteLine($"file sent");
		}

		private void SendMessage(ConnectedUSBDevice device, byte[] bytes, testXamarin.BLEModels.Packet.PacketType command, byte collarnumber, byte index, byte extendedData)
		{
			int maxMessageId = 0;
			if (device.MessagesToSend.Count > 0)
				maxMessageId = device.MessagesToSend.Max(t => t.MessageId);
			if (maxMessageId == int.MaxValue) {
				maxMessageId = 0;
			}
			int newMessageId = maxMessageId + 1;
			device.MessagesToSend.Add(new testXamarin.BLEModels.Packet.MessageToBase()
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
				Task.Run(async () =>
				{
					await SendDataAsync(device, bytes);
					Console.WriteLine($"message {newMessageId} command {command}  sent");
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
