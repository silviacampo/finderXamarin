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
			byte[] bytes = BLEModels.Packet.PacketHelper.BuildQuery(BLEModels.Packet.PacketType.UnitName, 0);
			SendData(device.SerialPort, bytes);
		}

		private void SendCollars(List<BLEModels.Collar> b, ConnectedUSBDevice device)
		{
			Console.WriteLine($"Sending collars");
			foreach (BLEModels.Collar collar in b)
			{
				byte[] bytes = BLEModels.Packet.PacketHelper.BuildCollar(collar);
				SendData(device.SerialPort, bytes);
			}
			Console.WriteLine($"Collars sent");
		}

		private void SendDownloadFile(string path)
		{
			Console.WriteLine($"Sending gps file");
			var index = (path.IndexOf("type") + 5);
			var length = 1;
			BLEModels.Packet.FileDescriptorType fileDescriptor = (BLEModels.Packet.FileDescriptorType)byte.Parse(path.Substring(index, length));

			List<BLEModels.Packet.MessageToBase> listBytes = BLEModels.Packet.PacketHelper.BuildFile(path, fileDescriptor);
			foreach (ConnectedUSBDevice d in devicesUSB)
			{
				SendDataAsync(d.SerialPort, d.Semaphore, listBytes.Select(b => b.Bytes).ToList());
			}
			Console.WriteLine($"GPS file sent");
		}

		private async void SendDataAsync(SerialPort serialPort, SemaphoreSlim semaphore, List<byte[]> input)
		{
			if (!serialPort.IsOpen)
				serialPort.Open();
			foreach (byte[] b in input)
			{
				try
				{
					await semaphore.WaitAsync();
					int offset = 0;
					int count = b.Length;
					serialPort.Write(b, offset, count);
					Console.WriteLine("data '{0}' has been sent to serial port", input);
				}
				catch (Exception ex)
				{
					var test = ex.Message;
				}
				finally
				{
					semaphore.Release();
				}
			}
		}

		private void SendData(SerialPort serialPort, byte[] input)
		{
			if (!serialPort.IsOpen)
				serialPort.Open();
			int offset = 0;
			int count = input.Length;
			serialPort.Write(input, offset, count);
			Console.WriteLine("data '{0}' has been sent to serial port", input);
		}

		private void SendData(SerialPort serialPort, string input)
		{
			if (!serialPort.IsOpen)
				serialPort.Open();

			serialPort.Write(input);
			Console.WriteLine("data '{0}' has been sent to serial port", input);
		}

	}
}
