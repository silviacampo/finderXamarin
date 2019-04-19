using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using testXamarin.Models;
using testXamarin.Services;
using testXamarin.WPF;
using Xamarin.Forms;

[assembly: Dependency(typeof(WPFUSBService))]
namespace testXamarin.WPF
{
	public partial class WPFUSBService : BaseComService, IUSBService
	{
		private int USBWait = GlobalService.USBWait;
		private bool mustStop = false;		

		private static byte[] bufferReceiving;

		public WPFUSBService() : base()
		{			
		}

		public void LoadServices(IDataStore<Base> baseDataStore, IDataStore<Collar> collarDataStore, IDownloadFileService downloadFileService, ILogManager logManager)
		{
			if (_baseDataStore == null)
			{
				InitServices(baseDataStore, collarDataStore, downloadFileService, logManager);
			}
		}

		public override void Start()
		{
			logger.Debug("Start WPFUSBService");

			InitSerialPort();
			Device.StartTimer(TimeSpan.FromSeconds(USBWait), loop);
			bool loop()
			{
				InitSerialPort();
				return !mustStop;
			}
		}

		private string[] GetPortNames() {
			return SerialPort.GetPortNames();
		}

		private void InitSerialPort() 
		{
			foreach (var d in connectedBases)
			{
				if (string.IsNullOrEmpty(d.HWId))
				{
					if (((ConnectedUSBDevice)d).SerialPort.IsOpen)
						((ConnectedUSBDevice)d).SerialPort.Close();
				}
			}
			string[] ports = GetPortNames();
			foreach (var p in ports.ToList())
			{
                if (connectedBases.FirstOrDefault(d => ((ConnectedUSBDevice)d).PortName == p) == null)
                {
                    ConnectedUSBDevice device = new ConnectedUSBDevice
                    {
                        PortName = p,
                        SerialPort = new SerialPort(p, 115200, Parity.None, 8, StopBits.One)
                        {
                            Handshake = Handshake.None,
                            ReadTimeout = 500,
                            WriteTimeout = 500
                        },
                        Semaphore = new SemaphoreSlim(1, 1),
                        MessagesToSend = new List<BLEModels.Packet.MessageToBase>()
                    };

                    try
                    {
                        device.SerialPort.DataReceived += SerialPortDataReceived;
                        device.SerialPort.Open();
                        connectedBases.Add(device);
						logger.Debug("WPFUSBService - new device added " + device.PortName);
						Task.Run(async () => { await SendGetName(device); });
                    }
                    catch {
                        device = null;
                    }
                }
			}
			foreach (var d in connectedBases)
			{
				if (!ports.Contains(((ConnectedUSBDevice)d).PortName))
				{
					if (((ConnectedUSBDevice)d).SerialPort.IsOpen)
					((ConnectedUSBDevice)d).SerialPort.Close();

					BroadcastBaseConnectionStatus(uint.Parse(d.HWId), false);

					connectedBases.Remove(d);
				}
			}
		}

		public override void Stop()
		{
			foreach (var device in connectedBases)
			{
				((ConnectedUSBDevice)device).SerialPort.Close();

                if (device.HWId != null)
                BroadcastBaseConnectionStatus(uint.Parse(device.HWId), false);
			}
			connectedBases.Clear();
		}
	}
}
