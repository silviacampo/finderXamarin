using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO.Ports;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using testXamarin.Models;
using testXamarin.Services;
using testXamarin.UWP;
using Windows.Devices.Enumeration;
using Windows.Devices.SerialCommunication;
using Windows.Devices.Usb;
using Xamarin.Forms;

[assembly: Dependency(typeof(UWPUSBService))]
namespace testXamarin.UWP
{
	public partial class UWPUSBService : BaseComService, IUSBService
	{
		private int USBWait = GlobalService.USBWait;
		private bool mustStop = false;

		private static byte[] bufferReceiving;

		public UWPUSBService() : base()
		{
        }

		public void LoadServices(IDataStore<Base> baseDataStore, IDataStore<Collar> collarDataStore, IDownloadFileService downloadFileService)
		{
			if (_baseDataStore == null)
			{
				InitServices(baseDataStore, collarDataStore, downloadFileService);
			}
		}

        public override void Start()
        {
            Task.Run(async () => { await InitSerialPortAsync(); });
            Device.StartTimer(TimeSpan.FromSeconds(USBWait), loop);
            bool loop()
            {
                Task.Run(async () => { await InitSerialPortAsync(); });
                return !mustStop;
            }
        }

        private async Task InitSerialPortAsync()
        {
			UInt32 vid = 0x045E;
			UInt32 pid = 0x0611;

			string aqs0 = UsbDevice.GetDeviceSelector(vid, pid);

			string aqs = SerialDevice.GetDeviceSelector();
            var deviceCollection = await DeviceInformation.FindAllAsync(aqs);
            List<string> ports = new List<string>();
            foreach (var item in deviceCollection)
            {
                SerialDevice serialDevice = await SerialDevice.FromIdAsync(item.Id);
                if (serialDevice != null)
                { 




                var portName = serialDevice.PortName;
					ports.Add(portName);
                }
            }
			foreach (var p in ports)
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
						await SendGetName(device);
					}
					catch (Exception e)
					{
                        var test = e.Message;
						device = null;
					}
				}
			}
			foreach (var d in connectedBases)
			{
				if (!ports.Contains(((ConnectedUSBDevice)d).PortName))
				{
					connectedBases.Remove(d);
				}
			}
		}

		public override void Stop()
		{
			foreach (var device in connectedBases)
			{
				((ConnectedUSBDevice)device).SerialPort.Close();
			}
		}
	}
}
