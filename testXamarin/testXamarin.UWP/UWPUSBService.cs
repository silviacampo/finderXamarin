using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using testXamarin.Models;
using testXamarin.Services;
using testXamarin.UWP;
using Windows.Devices.Enumeration;
using Windows.Devices.SerialCommunication;
using Windows.Storage.Streams;
using Xamarin.Forms;

[assembly: Dependency(typeof(UWPUSBService))]
namespace testXamarin.UWP
{
	public partial class UWPUSBService : BaseComService, IUSBService
	{
		private int USBWait = GlobalService.USBWait;
		private bool mustStop = false;

		DataWriter dataWriteObject = null;

		DataReader dataReaderObject = null;
		private CancellationTokenSource ReadCancellationTokenSource;

		private static byte[] bufferReceiving;

		public UWPUSBService() : base()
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
			//adding anding a watcher we will not need to pull 
			// https://docs.microsoft.com/en-us/windows-hardware/drivers/usbcon/how-to-connect-to-a-usb-device--uwp-app-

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
			// USB version
			//UInt32 vid = 0x0483;
			//UInt32 pid = 0x5740;

			//string aqs0 = UsbDevice.GetDeviceSelector(vid, pid);

			//var deviceCollection0 = await DeviceInformation.FindAllAsync(aqs0);
			//List<string> productsId = new List<string>();
			//foreach (var item in deviceCollection0) {
			//	try
			//	{
			//		//this is supposed to open the device
			//		UsbDevice usbDevice = await UsbDevice.FromIdAsync(item.Id);
			//		var productid = usbDevice.DeviceDescriptor.ProductId.ToString();
			//		productsId.Add(productid);
			//		UsbSetupPacket initSetupPacket = new UsbSetupPacket
			//		{
			//			RequestType = new UsbControlRequestType
			//			{
			//				Direction = UsbTransferDirection.Out,
			//				Recipient = UsbControlRecipient.Device,
			//				ControlTransferType = UsbControlTransferType.Vendor
			//			},
			//			Request = 2,
			//			Value = 1,
			//			Length = 0
			//		};
			//		uint i = await usbDevice.SendControlOutTransferAsync(initSetupPacket);

			//		var buffer = new Windows.Storage.Streams.Buffer(10);

			//		UsbSetupPacket initSetupPacket1 = new UsbSetupPacket
			//		{
			//			RequestType = new UsbControlRequestType
			//			{
			//				Direction = UsbTransferDirection.In,
			//				Recipient = UsbControlRecipient.Device,
			//				ControlTransferType = UsbControlTransferType.Vendor,
			//			},
			//			Request = 2,
			//			Length = 10
			//		};

			//		var input = await usbDevice.SendControlInTransferAsync(initSetupPacket1, buffer);

			//		usbDevice.Dispose();
			//	}
			//	catch (Exception exception)
			//	{
			//		var test = exception.Message.ToString();					
			//	}

			//}


			string aqs = SerialDevice.GetDeviceSelector();
            var deviceCollection = await DeviceInformation.FindAllAsync(aqs);
            List<SerialDevice> serialdevices = new List<SerialDevice>();
            foreach (var item in deviceCollection)
            {
                SerialDevice serialDevice = await SerialDevice.FromIdAsync(item.Id);
                if (serialDevice != null)
                {
					serialdevices.Add(serialDevice);
                }
            }
			foreach (var p in serialdevices)
			{
				if (connectedBases.FirstOrDefault(d => ((ConnectedUSBDevice)d).PortName == p.PortName) == null)
				{
					p.WriteTimeout = TimeSpan.FromMilliseconds(1000);
					p.ReadTimeout = TimeSpan.FromMilliseconds(1000);
					p.BaudRate = 9600;
					p.Parity = SerialParity.None;
					p.StopBits = SerialStopBitCount.One;
					p.DataBits = 8;
					p.Handshake = SerialHandshake.None;

					ConnectedUSBDevice device = new ConnectedUSBDevice
					{
						PortName = p.PortName,
						SerialDevice = p,
						ListenMustStop = false,
						Semaphore = new SemaphoreSlim(1, 1),
						MessagesToSend = new List<BLEModels.Packet.MessageToBase>()
					};

					try
					{
						//device.SerialPort.DataReceived += SerialPortDataReceived;
						Task.Run(async () => { await Listen(device); });
						//device.SerialPort.Open();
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
			foreach (ConnectedUSBDevice d in connectedBases)
			{
				if (!serialdevices.Exists(s =>s.PortName == d.PortName))
				{
					d.ListenMustStop = true;
					d.SerialDevice.Dispose();

					BroadcastBaseConnectionStatus(d.HWId, false);
					connectedBases.Remove(d);
				}
			}
		}

		public override void Stop()
		{
			foreach (ConnectedUSBDevice device in connectedBases)
			{
				device.ListenMustStop = true;
				device.SerialDevice.Dispose();
				BroadcastBaseConnectionStatus(device.HWId, false);
			}
			connectedBases = null;
			mustStop = true;
		}
	}
}
