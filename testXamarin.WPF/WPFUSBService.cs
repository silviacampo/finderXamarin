using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO.Ports;
using System.Linq;
using testXamarin.Models;
using testXamarin.Services;
using testXamarin.WPF;
using Xamarin.Forms;

[assembly: Dependency(typeof(WPFUSBService))]
namespace testXamarin.WPF
{
	public class WPFUSBService : IUSBService
	{
		public static List<BLEModels.Base> bases;
		public static List<BLEModels.Collar> collars;
		public static ObservableCollection<ConnectedUSBDevice> devicesUSB;
		IDataStore<Base> _baseDataStore;
		IDataStore<Collar> _collarDataStore;

        public WPFUSBService()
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
                    SendCollars(new List<BLEModels.Collar>() { b });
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

		public void Start()
		{
			InitSerialPort();
			SendCollars(collars);

			//Console.WriteLine("Send data:");
			//string input = string.Empty;
			//while (input != "exit")
			//{
				//Thread.Sleep(3000);
				
				//input = "~";
				//SendData(input);
			//}
		}

		private void SendCollars(List<BLEModels.Collar> b)
		{
			Console.WriteLine($"Sending collars");
			foreach (BLEModels.Collar collar in b)
			{
				BLEModels.Packet.Packet p = new BLEModels.Packet.Packet(BLEModels.Packet.PacketType.InitCollar)
				{
					Data = new BLEModels.Packet.InitCollarStruct
					{
						CollarNumber = collar.CollarNumber,
						UnitId = collar.HWId,
						Hash = 0
					}
				};
				byte[] bytes = p.Serialize();
				foreach (var device in devicesUSB)
				{
					SendData(device.SerialPort, bytes);
				}
			}
			Console.WriteLine($"Collars sent");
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

		private void InitSerialPort()
		{
            var test = SerialPort.GetPortNames();
            foreach (var b in bases)
			{      

                if (devicesUSB.FirstOrDefault(d=>d.HWId == b.HWId) == null)
                {
                    ConnectedUSBDevice device = new ConnectedUSBDevice();
                    device.HWId = b.HWId;
                    device.SerialPort = new SerialPort(device.HWId, 9600, Parity.None, 8, StopBits.One)
                    {
                        Handshake = Handshake.None,
                        ReadTimeout = 500,
                        WriteTimeout = 500
                    };

                    device.SerialPort.DataReceived += SerialPortDataReceived;
                    //device.SerialPort.Open();
                    devicesUSB.Add(device);
                }


			}
		}

		private void SerialPortDataReceived(object sender, SerialDataReceivedEventArgs e)
		{
			SerialPort sp = (SerialPort)sender;
			int size = sp.BytesToRead;
			var bytes = new byte[size];
			sp.Read(bytes, 0, bytes.Length);
			var pq = BLEModels.Packet.Packet.DeserializeAndValidate(bytes);
			List<Tuple<string, string>> values = pq.GetValues();
			Console.WriteLine($"{pq.ToString()}");
		}

		public void Stop()
		{
			foreach (var device in devicesUSB)
			{
				device.SerialPort.Close();
			}
		}
	}

	public class ConnectedUSBDevice
	{
		public string HWId { get; set; }
        public string PortName { get; set; }
		public SerialPort SerialPort { get; set; }
	}

}
