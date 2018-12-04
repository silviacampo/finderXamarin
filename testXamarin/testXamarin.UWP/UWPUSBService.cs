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
using Xamarin.Forms;

[assembly: Dependency(typeof(UWPUSBService))]
namespace testXamarin.UWP
{
    class UWPUSBService : IUSBService
    {
        public static List<BLEModels.Base> bases;
        public static List<BLEModels.Collar> collars;
        public static ObservableCollection<ConnectedUSBDevice> devicesUSB;
        IDataStore<Base> _baseDataStore;
        IDataStore<Collar> _collarDataStore;

        public UWPUSBService()
        {
            if (devicesUSB == null)
            {
                devicesUSB = new ObservableCollection<ConnectedUSBDevice>();

                MessagingCenter.Subscribe<IWebSocketService, List<Base>>(this, MessagingCenterService.Items.StoreBases.ToString(), (obj, items) =>
                {
                    bases = new List<BLEModels.Base>();
                    foreach (Base mb in items)
                    {
                        BLEModels.Base bb = BLEModels.Base.FromModelBase(mb);
                        bases.Add(bb);
                    }
                    Start();
                });

                MessagingCenter.Subscribe<IWebSocketService, Base>(this, MessagingCenterService.Items.NewBase.ToString(), (obj, item) =>
                {
                    BLEModels.Base b = BLEModels.Base.FromModelBase(item as Base);
                    bases.Add(b);
                });

                MessagingCenter.Subscribe<IWebSocketService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), (obj, item) =>
                {
                    BaseStatus bc = item as BaseStatus;
                    var found = bases.FirstOrDefault(x => x.BaseNumber == bc.BaseNumber);
                    found.IsConnected = bc.IsConnected; //to another base
                });

                MessagingCenter.Subscribe<IWebSocketService, int>(this, MessagingCenterService.Items.RemoveBase.ToString(), (obj, item) =>
                {
                    var found = bases.FirstOrDefault(x => x.BaseNumber == item);
                    bases.Remove(found);
                });

                MessagingCenter.Subscribe<IWebSocketService, List<Collar>>(this, MessagingCenterService.Items.StoreCollars.ToString(), (obj, items) =>
                {
                    collars = new List<BLEModels.Collar>();
                    foreach (Collar mc in items)
                    {
                        BLEModels.Collar bc = BLEModels.Collar.FromModelCollar(mc);
                        collars.Add(bc);
                    }
                });

                MessagingCenter.Subscribe<IWebSocketService, Collar>(this, MessagingCenterService.Items.NewCollar.ToString(), (obj, item) =>
                {
                    BLEModels.Collar b = BLEModels.Collar.FromModelCollar(item as Collar);
                    collars.Add(b);
                });

                MessagingCenter.Subscribe<IWebSocketService, CollarStatus>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString(), (obj, item) =>
                {
                    CollarStatus b = item as CollarStatus;
                    var found = collars.FirstOrDefault(x => x.CollarNumber == b.CollarNumber);
                    found.IsConnected = b.IsConnected;
                    found.BaseNumber = b.BaseNumber;
                });

                MessagingCenter.Subscribe<IWebSocketService, int>(this, MessagingCenterService.Items.RemoveCollar.ToString(), (obj, item) =>
                {
                    var found = collars.FirstOrDefault(x => x.CollarNumber == item);
                    collars.Remove(found);
                });

                MessagingCenter.Subscribe<IWebSocketService, string>(this, MessagingCenterService.Items.DownloadFile.ToString(), (obj, path) => {
                    SendDownloadFile(path);
                });
            }
        }
        public void LoadItems(IDataStore<Base> baseDataStore, IDataStore<Collar> collarDataStore)
        {
            _baseDataStore = baseDataStore;
            _collarDataStore = collarDataStore;

            LoadItems();
        }

        private void LoadItems()
        {
            bases = new List<BLEModels.Base>();
            foreach (Base mb in _baseDataStore.GetItemsAsync(true).ToList())
            {
                BLEModels.Base bb = BLEModels.Base.FromModelBase(mb);
                bases.Add(bb);
            }
            collars = new List<BLEModels.Collar>();
            foreach (Collar mc in _collarDataStore.GetItemsAsync(true).ToList())
            {
                BLEModels.Collar bc = BLEModels.Collar.FromModelCollar(mc);
                collars.Add(bc);
            }
        }

        private int USBWait = 60;
        private bool mustStop = false;
        public void Start()
        {
            Task.Run(async () => { await InitSerialPortAsync(); });
            Device.StartTimer(TimeSpan.FromSeconds(USBWait), loop);
            bool loop()
            {
                Task.Run(async () => { await InitSerialPortAsync(); });
                return !mustStop;
            }


            //Console.WriteLine("Send data:");
            //string input = string.Empty;
            //while (input != "exit")
            //{
            //Thread.Sleep(3000);

            //input = "~";
            //SendData(input);
            //}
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
			Console.WriteLine($"Sending file");
			string[] pathParts = path.Split('/');
			var type = pathParts[pathParts.Length - 2];
			BLEModels.Packet.FileDescriptorType fileDescriptor = (BLEModels.Packet.FileDescriptorType)byte.Parse(type);

			List<BLEModels.Packet.MessageToBase> listBytes = BLEModels.Packet.PacketHelper.BuildFile(path, fileDescriptor);
			foreach (ConnectedUSBDevice d in devicesUSB)
			{
				foreach (BLEModels.Packet.MessageToBase msg in listBytes)
				{
					SendMessage(d, msg.Bytes, (BLEModels.Packet.PacketType)msg.Command, msg.CollarNumber, (byte)msg.Index, msg.ExtendedData);
				}
			}
			Console.WriteLine($"file sent");
		}

		private void SendMessage(ConnectedUSBDevice device, byte[] bytes, BLEModels.Packet.PacketType command, byte collarnumber, byte index, byte extendedData)
		{
			int maxMessageId = 0;
			if (device.MessagesToSend.Count > 0)
				maxMessageId = device.MessagesToSend.Max(t => t.MessageId);
			if (maxMessageId == int.MaxValue)
			{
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

        private async System.Threading.Tasks.Task InitSerialPortAsync()
        {
            string aqs = SerialDevice.GetDeviceSelector();
            var deviceCollection = await DeviceInformation.FindAllAsync(aqs);
            List<string> portNamesList = new List<string>();
            foreach (var item in deviceCollection)
            {
                var serialDevice = await SerialDevice.FromIdAsync(item.Id);
                if (serialDevice != null)
                { 
                var portName = serialDevice.PortName;
                portNamesList.Add(portName);
                }
            }
            foreach (var p in portNamesList)
            {
                if (devicesUSB.FirstOrDefault(d => d.PortName == p) == null)
                {
                    ConnectedUSBDevice device = new ConnectedUSBDevice
                    {
                        PortName = p,
                        SerialPort = new SerialPort(p, 9600, Parity.None, 8, StopBits.One)
                        {
                            Handshake = Handshake.None,
                            ReadTimeout = 500,
                            WriteTimeout = 500
                        }
                    };

                    device.SerialPort.DataReceived += SerialPortDataReceived;
                    device.SerialPort.Open();
                    devicesUSB.Add(device);
                    SendGetName(device);
                }
            }
        }

		private void SendGetName(ConnectedUSBDevice device)
		{
			byte[] bytes = BLEModels.Packet.PacketHelper.BuildQuery(BLEModels.Packet.PacketType.UnitName, 0, 0, 0);
			SendMessage(device, bytes, BLEModels.Packet.PacketType.UnitName, 0, 0, 0);
		}

		private void SerialPortDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            SerialPort sp = (SerialPort)sender;
            int size = sp.BytesToRead;
            var bytes = new byte[size];
            sp.Read(bytes, 0, bytes.Length);
            var pq = BLEModels.Packet.Packet.DeserializeAndValidate(bytes);
            List<Tuple<string, string>> values = pq.GetValues();
            byte addr = pq.GetCollar();
            if (addr == 0)
            {
                //base info
                switch ((byte)pq.Header.Command)
                {
                    case (byte)BLEModels.Packet.PacketType.UnitName:
                        string name = values.First(v => v.Item1 == "Name").Item2.Trim(new char[] { (char)0 }); ;
                        var b = bases.FirstOrDefault(c => c.HWId == name);
                        if (b != null)
                        {
                            var p = devicesUSB.FirstOrDefault(v => v.PortName == sp.PortName);
                            p.HWId = b.HWId;
                            SendCollars(collars, p);
                        }
                        break;
                    default:
                        break;
                }
            }
        }

        public void Stop()
        {
            foreach (var device in devicesUSB)
            {
                device.SerialPort.Close();
            }
        }

		public void InitGetPortName(GetPortName getPortNames)
		{
			throw new NotImplementedException();
		}
	}
}
