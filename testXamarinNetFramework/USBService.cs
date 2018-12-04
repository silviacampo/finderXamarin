using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.IO.Ports;
using System.Linq;
using System.Threading;
using testXamarin.Models;
using testXamarin.Services;
using testXamarinNetFramework;
using Xamarin.Forms;

[assembly: Dependency(typeof(USBService))]
namespace testXamarinNetFramework
{
	public partial class USBService : IUSBService
	{
		public static List<testXamarin.BLEModels.Base> bases;
		public static List<testXamarin.BLEModels.Collar> collars;
		public static ObservableCollection<ConnectedUSBDevice> devicesUSB;
		IDataStore<Base> _baseDataStore;
		IDataStore<Collar> _collarDataStore;

		private int USBWait = 60;
		private bool mustStop = false;

		private static testXamarin.Services.GetPortName _getPortNames;

		public USBService()
        {
            if (devicesUSB == null)
            {
                devicesUSB = new ObservableCollection<ConnectedUSBDevice>();
				devicesUSB.CollectionChanged += DevicesUSB_CollectionChanged;

				MessagingCenter.Subscribe<IWebSocketService, List<Base>>(this, MessagingCenterService.Items.StoreBases.ToString(), (obj, items) =>
                {
                    bases = new List<testXamarin.BLEModels.Base>();
                    foreach (Base mb in items)
                    {
						testXamarin.BLEModels.Base bb = testXamarin.BLEModels.Base.FromModelBase(mb);
                        bases.Add(bb);
                    }
                    Start();
                });

                MessagingCenter.Subscribe<IWebSocketService, Base>(this, MessagingCenterService.Items.NewBase.ToString(), (obj, item) =>
                {
					testXamarin.BLEModels.Base b = testXamarin.BLEModels.Base.FromModelBase(item as Base);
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
                    collars = new List<testXamarin.BLEModels.Collar>();
                    foreach (Collar mc in items)
                    {
						testXamarin.BLEModels.Collar bc = testXamarin.BLEModels.Collar.FromModelCollar(mc);
                        collars.Add(bc);
                    }
                });

				MessagingCenter.Subscribe<IWebSocketService, Collar>(this, MessagingCenterService.Items.NewCollar.ToString(), (obj, item) =>
				{
					testXamarin.BLEModels.Collar b = testXamarin.BLEModels.Collar.FromModelCollar(item as Collar);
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

		public void InitGetPortName(testXamarin.Services.GetPortName getPortNames) {
			_getPortNames = getPortNames;
		}

		public void LoadItems(IDataStore<Base> baseDataStore, IDataStore<Collar> collarDataStore)
		{
			_baseDataStore = baseDataStore;
			_collarDataStore = collarDataStore;

			LoadItems();
		}

		private void DevicesUSB_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			Console.WriteLine($"discover devices change {devicesUSB.Count()}");
			MessagingCenter.Send<IBaseComService, List<string>>(this, MessagingCenterService.Items.BLEDiscoverDevices.ToString(), devicesUSB.Select(d => d.HWId).ToList());
		}

        private void LoadItems()
		{
			bases = new List<testXamarin.BLEModels.Base>();
			foreach (Base mb in _baseDataStore.GetItemsAsync(true).ToList())
			{
				testXamarin.BLEModels.Base bb = testXamarin.BLEModels.Base.FromModelBase(mb);
				bases.Add(bb);
			}
			collars = new List<testXamarin.BLEModels.Collar>();
			foreach (Collar mc in _collarDataStore.GetItemsAsync(true).ToList())
			{
				testXamarin.BLEModels.Collar bc = testXamarin.BLEModels.Collar.FromModelCollar(mc);
				collars.Add(bc);
			}
		}

		public void Start()
		{
			InitSerialPort(_getPortNames);
			Device.StartTimer(TimeSpan.FromSeconds(USBWait), loop);
			bool loop()
			{
				InitSerialPort(_getPortNames);
				return !mustStop;
			}
		}

		private void InitSerialPort(testXamarin.Services.GetPortName getPortNames)
		{
			List<string> ports = getPortNames();
			foreach (var p in ports.ToList())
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
						},
						Semaphore = new SemaphoreSlim(1, 1),
						MessagesToSend = new List<testXamarin.BLEModels.Packet.MessageToBase>()
					};

					device.SerialPort.DataReceived += SerialPortDataReceived;
					device.SerialPort.Open();
					devicesUSB.Add(device);
					SendGetName(device);
				}
			}
			foreach (var d in devicesUSB) {
				if (!ports.Contains(d.PortName)) {
					devicesUSB.Remove(d);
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

	}
}
