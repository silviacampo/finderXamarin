using Plugin.BluetoothLE;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
using testXamarin.Models;
using Xamarin.Forms;

namespace testXamarin.Services
{
	public partial class BLEService : IBLEService
	{
		public static List<BLEModels.Base> bases;
		public static List<BLEModels.Collar> collars;
		public static ObservableCollection<BLEModels.ConnectedBLEDevice> devicesBLE;
		IDataStore<Base> _baseDataStore;
		IDataStore<Collar> _collarDataStore;

		IDisposable whenstatuschangedSubscribe;

		public const int TimeoutTimerResolution = GlobalService.BaseComTimeoutTimerResolution;
		public const int MessageTimeOut = GlobalService.BaseComMessageTimeOut;
		public const int MessageMaxAttempts = GlobalService.BaseComMessageMaxAttempts;
		private Timer TimeoutTimer;

		private static bool wssConnected;

		public const string receivingCharacteristic = GlobalService.ReceivingCharacteristicName;
		public const string sendingCharacteristic = GlobalService.SendingCharacteristicName;

		private int bleActive = GlobalService.BleActive;
		private int bleSleep = GlobalService.BleSleep;
		private bool mustStop = false;

		IDisposable scanSubscribe;
		const int bleStop = 0;
		const int bleNotScanning = 1;
		const int bleScanning = 2;

		public BLEService(IDataStore<Base> baseDataStore, IDataStore<Collar> collarDataStore)
		{
			if (devicesBLE == null)
			{
				devicesBLE = new ObservableCollection<BLEModels.ConnectedBLEDevice>();
				devicesBLE.CollectionChanged += DevicesBLE_CollectionChanged;

				_baseDataStore = baseDataStore;
				_collarDataStore = collarDataStore;

				LoadItems();

				TimeoutTimer = new Timer(CheckMessagesTimeOut,null,TimeSpan.Zero, TimeSpan.FromSeconds(TimeoutTimerResolution));

				if (CrossBleAdapter.Current != null)
				{
					if (Device.RuntimePlatform == Device.Android)
						CrossBleAdapter.Current.SetAdapterState(true);

					whenstatuschangedSubscribe = CrossBleAdapter.Current.WhenStatusChanged().Subscribe(observer =>
					{
						Console.WriteLine($"BLE adapter status {observer}");
                        if (observer == AdapterStatus.PoweredOn) //Unknown, Resetting, Unsupported, Unauthorized, PoweredOff, PoweredOn
                        {
                            Scan();
                        }
                        else {
                            MessagingCenter.Send<object, int>(this, MessagingCenterService.Items.BLEStatus.ToString(), bleStop);

                        }
					});
				}

				MessagingCenter.Subscribe<IWebSocketService, List<Base>>(this, MessagingCenterService.Items.StoreBases.ToString(), (obj, items) =>
				{
					bases = new List<BLEModels.Base>();
					foreach (Base mb in items)
					{
						BLEModels.Base bb = BLEModels.Base.FromModelBase(mb);
						bases.Add(bb);
					}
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
						foreach (var dev in devicesBLE)
						{
							Task.Run(async () => { await SendCollars(dev, collars); });
						}
					}
				});

				MessagingCenter.Subscribe<IWebSocketService, Collar>(this, MessagingCenterService.Items.NewCollar.ToString(), (obj, item) =>
				{
					BLEModels.Collar b = BLEModels.Collar.FromModelCollar(item as Collar);
					collars.Add(b);
					foreach (var dev in devicesBLE)
					{
						Task.Run(async () => { await SendCollars(dev, new List<BLEModels.Collar>() { b }); });
					}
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
					Task.Run(async () => { await SendDownloadFileAsync(path); });
				});
			}
		}

		private void CheckMessagesTimeOut(object state)
		{
			foreach(BLEModels.ConnectedBLEDevice d in devicesBLE){
				if (d.MessagesToSend.Count > 0)
				if (d.LastMessageSent.Year != 1 && d.LastMessageSent.AddSeconds(MessageTimeOut) < DateTime.Now) { //message expires
					var msg = d.MessagesToSend[0];
					if (msg.Attempt >= MessageMaxAttempts)
					{
						d.MessagesToSend.Remove(msg);
						Console.WriteLine($"message {msg.MessageId} dump for timeout");
					}
					Task.Run(async () => {
						await WriteMessageAsync(d);
						Console.WriteLine($"message {d.MessagesToSend[0].MessageId} sent for timeout");
					});
				}
			}
		}

		public void Start()
		{
			Scan();
			Task.Run(async () =>
			{
				await Task.Delay(bleActive * 1000);
				CrossBleAdapter.Current.StopScan();
				scanSubscribe?.Dispose();
				MessagingCenter.Send<object, int>(this, MessagingCenterService.Items.BLEStatus.ToString(), bleNotScanning);
			});
			Device.StartTimer(TimeSpan.FromSeconds(bleSleep), loop);
			bool loop()
			{
				Scan();
				Task.Run(async () =>
				{
					await Task.Delay(bleActive * 1000);
					CrossBleAdapter.Current.StopScan();
					scanSubscribe.Dispose();
					MessagingCenter.Send<object, int>(this, MessagingCenterService.Items.BLEStatus.ToString(), bleNotScanning);
				});
				return !mustStop;
			}
		}

		private void Scan()
		{
			try
			{
				if (CrossBleAdapter.Current != null && CrossBleAdapter.Current.Status == AdapterStatus.PoweredOn && !CrossBleAdapter.Current.IsScanning)
				{
					var scan = CrossBleAdapter.Current.Scan();
					MessagingCenter.Send<object, int>(this, MessagingCenterService.Items.BLEStatus.ToString(), bleScanning);
					scanSubscribe = scan.Subscribe(scanResult =>
					{
						try
						{
							if (bases != null)
								if (scanResult.Device.Name != null)
									if (bases.Exists(c => c.HWId == scanResult.Device.Name))
									{
										IDevice device = scanResult.Device;
										if (devicesBLE.FirstOrDefault(d => d.HWId == device.Name) == null && device.IsDisconnected())
										{
											ConnectionConfig config = new ConnectionConfig
											{
												AutoConnect = true,
												AndroidConnectionPriority = ConnectionPriority.High
											};

											device.Connect(config);

											var connectedDevice = new BLEModels.ConnectedBLEDevice
											{
												HWId = device.Name,
												MessagesToSend = new List<BLEModels.Packet.MessageToBase>()
											};
											devicesBLE.Add(connectedDevice);

											AttachHandlers(device, connectedDevice);

											if (bases.TrueForAll(a => a.IsConnected))
											{
												CrossBleAdapter.Current.StopScan();
												MessagingCenter.Send<object, int>(this, MessagingCenterService.Items.BLEStatus.ToString(), bleNotScanning);
											}
										}
									}
						}
						catch (Exception e)
						{
							var testerror = e.Message;
						}
					});
				}
				if (CrossBleAdapter.Current.IsScanning)
				{
					MessagingCenter.Send<object, int>(this, MessagingCenterService.Items.BLEStatus.ToString(), bleScanning);
				}
				else
				{
					MessagingCenter.Send<object, int>(this, MessagingCenterService.Items.BLEStatus.ToString(), bleNotScanning);
				}

			}
			catch (Exception e)
			{
				var error = e;
			}
		}

		public void Stop()
		{
			try
			{
				if (CrossBleAdapter.Current != null)
				{
					CrossBleAdapter.Current.StopScan();
					scanSubscribe?.Dispose();
					MessagingCenter.Send<object, int>(this, MessagingCenterService.Items.BLEStatus.ToString(), bleStop);
					List<IDevice> devices = CrossBleAdapter.Current.GetConnectedDevices().ToList();
					foreach (var device in devices)
					{
						device.CancelConnection();
					}
					foreach (var device in devicesBLE)
					{
						device.Remove();
					}
					devicesBLE.Clear();
				}
			}
			catch (Exception e)
			{
			}
		}

		public void WSSConnected(bool v)
		{
			wssConnected = v;
			if (devicesBLE == null)
			{
				//foreach (var d in devicesBLEConnected)
				//{
				// write de changement in a characteristic
				//}
			}
		}

		public bool IsEnabled()
		{
			return CrossBleAdapter.Current.Status == AdapterStatus.PoweredOn;
		}

        public bool IsScanning()
		{
			return CrossBleAdapter.Current.IsScanning;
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

		private void AttachHandlers(IDevice device, BLEModels.ConnectedBLEDevice connectedDevice)
		{
			connectedDevice.WhenconnectedSubscribe = device.WhenConnected().Subscribe(obs =>
			{
				Console.WriteLine($"Connected {obs.Name}");
				var b = bases.Find(c => c.HWId == obs.Name);
				b.IsConnected = true;
				BaseStatus bs = new BaseStatus
				{
					BaseNumber = b.BaseNumber,
					IsConnected = b.IsConnected,
					ConnectedTo = "Me",
					IsCharging = false,
					IsPlugged = false,
					Battery = 0,
					HasBattery = false,
					Radio = 0
				};
				MessagingCenter.Send<IBaseComService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), bs);
			});

			connectedDevice.WhendisconnectedSubscribe = device.WhenDisconnected().Subscribe(obs =>
			{
				Console.WriteLine($"Disconnected {obs.Name}");
				var b1 = bases.Find(c => c.HWId == obs.Name);
				b1.IsConnected = false;
				BaseStatus bst = new BaseStatus
				{
					BaseNumber = b1.BaseNumber,
					IsConnected = b1.IsConnected,
					ConnectedTo = string.Empty,
					IsCharging = false,
					IsPlugged = false,
					Battery = 0,
					HasBattery = false,
					Radio = 0
				};
				MessagingCenter.Send<IBaseComService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), bst);
			});

			connectedDevice.WhenanycharacteristicdiscoveredSubscribe = device.WhenAnyCharacteristicDiscovered().Subscribe(characteristic =>
			{
				Console.WriteLine($"Found characteristic {device.Name}");
				if (characteristic.Uuid.ToString() == receivingCharacteristic)
				{
					Console.WriteLine($"Found receiving characteristic {device.Name}");
					connectedDevice.ReceivingGC = new BLEModels.GattCharacteristic(characteristic);
					Listen(connectedDevice.ReceivingGC, device.Name);
				}
				if (characteristic.Uuid.ToString() == sendingCharacteristic)
				{
					Console.WriteLine($"Found sending characteristic {device.Name}");
					connectedDevice.SendingGC = new BLEModels.GattCharacteristic(characteristic);
					ListenReception(connectedDevice.SendingGC, device.Name);
					Task.Run(async () => {
						await WriteMessageAsync(connectedDevice);
						Console.WriteLine($"message {connectedDevice.MessagesToSend[0].MessageId} sent for characteristic discovered");
						await SendCollars(connectedDevice, collars);
					});
				}
			});
		}

		private void ListenReception(BLEModels.GattCharacteristic gc, string HWId)
		{
			if (gc.Characteristic.CanNotify())
			{
				gc.RegisterandnotifySubscribe = gc.Characteristic.RegisterAndNotify(true).Subscribe(obj =>
				{
					UpdateLastMessage(HWId);
					gc.ReleaseSemaphore();
				});
			}
		}

		private void DevicesBLE_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
		{
			Console.WriteLine($"discover devices change {devicesBLE.Count()}");
			MessagingCenter.Send<IBaseComService, List<string>>(this, MessagingCenterService.Items.BLEDiscoverDevices.ToString(), devicesBLE.Select(d => d.HWId).ToList());
		}
		
	}
}
