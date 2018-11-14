using System;
using System.IO.Ports;
using testXamarin.Services;
using testXamarin.WPF;
using Xamarin.Forms;

[assembly: Dependency(typeof(WPFUSBService))]
namespace testXamarin.WPF
{
	public class WPFUSBService : IUSBService
	{
		private SerialPort _serialPort;

		public void Start()
		{
			InitSerialPort();
			Console.WriteLine("Send data:");
			string input = string.Empty;
			while (input != "exit")
			{
				//Thread.Sleep(3000);
				//send collars
				input = "~";
				SendData(input);
			}
		}

		private void SendData(string input)
		{
			if (!_serialPort.IsOpen)
				_serialPort.Open();

			_serialPort.Write(input);
			Console.WriteLine("data '{0}' has been sent to serial port", input);
		}

		private void InitSerialPort()
		{
			_serialPort = new SerialPort("COM5", 9600, Parity.None, 8, StopBits.One)
			{
				Handshake = Handshake.None,
				ReadTimeout = 500,
				WriteTimeout = 500
			};

			_serialPort.DataReceived += SerialPortDataReceived;
			_serialPort.Open();
			return;
		}

		private void SerialPortDataReceived(object sender, SerialDataReceivedEventArgs e)
		{
			//Thread.Sleep(2000);
			var buffer = new byte[100];
			double deltaV1 = ((buffer[1] * 65535 + buffer[2] * 255 + buffer[3]) * 5) / 102400;
			double X = (25.73 * deltaV1) + (-4.27);
			double Y = (25.61 * deltaV1) + (-3.79);
			Console.WriteLine("X: {0}; Y: {1}", X, Y);
		}
	}
}
