using Newtonsoft.Json;
using Plugin.BluetoothLE;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using testXamarin.Models;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace testXamarin.Services
{
	public class BLEService : IBLEService
	{
		public static List<BLEModels.Base> bases;
		public static List<BLEModels.Collar> collars;
		public static ObservableCollection<BLEModels.ConnectedBLEDevice> devicesBLE;
		IDataStore<Base> _baseDataStore;
		IDataStore<Collar> _collarDataStore;

		private static bool wssConnected;

		public const string receivingCharacteristic = "0000ffe2-0000-1000-8000-00805f9b34fb";
		public const string sendingCharacteristic = "0000ffe1-0000-1000-8000-00805f9b34fb";

		private void DevicesBLE_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
		{
			Console.WriteLine($"discover devices change {devicesBLE.Count()}");
			MessagingCenter.Send<IBLEService, List<string>>(this, MessagingCenterService.Items.BLEDiscoverDevices.ToString(), devicesBLE.Select(d => d.Name).ToList());
		}
		IDisposable whenstatuschangedSubscribe;
		public BLEService(IDataStore<Base> baseDataStore, IDataStore<Collar> collarDataStore)
		{
			if (devicesBLE == null)
			{
				devicesBLE = new ObservableCollection<BLEModels.ConnectedBLEDevice>();
				devicesBLE.CollectionChanged += DevicesBLE_CollectionChanged;

				_baseDataStore = baseDataStore;
				_collarDataStore = collarDataStore;

				LoadItems();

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
				 MessagingCenter.Send<IBLEService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), bs);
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
				 MessagingCenter.Send<IBLEService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), bst);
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
                     if (connectedDevice.MessagesToSend.Count > 0) {
                         Task.Run(async () => {
                             await connectedDevice.SendingGC.DoWrite(connectedDevice.MessagesToSend[0].Bytes);
                             await SendCollars(connectedDevice, collars);
                         });
                     }
                     else {
                         Task.Run(async () => {
                             await SendCollars(connectedDevice, collars);
                         });
                     }                  
				 }
			 });
		}

		private void Listen(BLEModels.GattCharacteristic gc, string HWId)
		{
			if (gc.Characteristic.CanNotify())
			{
				gc.RegisterandnotifySubscribe = gc.Characteristic.RegisterAndNotify(true).Subscribe(obj =>
				{
					UpdateLastMessage(HWId);
					HandleMessages(obj.Data, HWId);
				});
			}
		}

        public static DateTime UnixTimestampToDateTime(string time)
        {
            double unixTime = double.Parse(time);
            DateTime unixStart = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
            long unixTimeStampInTicks = (long)(unixTime * TimeSpan.TicksPerSecond);
            return new DateTime(unixStart.Ticks + unixTimeStampInTicks, System.DateTimeKind.Utc);
        }

        private void HandleMessages(byte[] data, string HWId)
		{
			try
			{
				Console.WriteLine($"Receive message {HWId}");
				byte[] bytes = data;
				var pq = BLEModels.Packet.Packet.DeserializeAndValidate(bytes);
				List<Tuple<string, string>> values = pq.GetValues();
				Console.WriteLine($"{pq.ToString()}");
				byte addr = pq.GetCollar();
				if (pq.Header.Command == BLEModels.Packet.PacketType.Acknowledge)
				{
					var ba = devicesBLE.FirstOrDefault(b => b.Name == HWId);
					if (ba != null)
					{
						foreach (var msg in ba.MessagesToSend.OrderBy(m => m.MessageId))
						{
							if (msg.Command == byte.Parse(values.First(v => v.Item1 == "Command").Item2) &&
								msg.CollarNumber == byte.Parse(values.First(v => v.Item1 == "CollarNumber").Item2) &&
								msg.ExtendedData == byte.Parse(values.First(v => v.Item1 == "ExtendedData").Item2) &&
								msg.Index == uint.Parse(values.First(v => v.Item1 == "Index").Item2))
							{

								if (msg.Return != 0 && byte.Parse(values.First(v => v.Item1 == "Return").Item2) != 0)
								{
									//signal to execute the next
									//m.MessageId +1
									var nextMsg = ba.MessagesToSend.FirstOrDefault(m => m.MessageId == (msg.MessageId + 1));
									if (nextMsg != null)
										Task.Run(async () => { await ba.SendingGC.DoWrite(nextMsg.Bytes); });
									break;
								}

								msg.Return = byte.Parse(values.First(v => v.Item1 == "Return").Item2);
								if (msg.Return == 0)
								{
									//signal to execute the next
									//m.MessageId +1
									var nextMsg = ba.MessagesToSend.FirstOrDefault(m => m.MessageId == (msg.MessageId + 1));
									if (nextMsg != null)
										Task.Run(async () => { await ba.SendingGC.DoWrite(nextMsg.Bytes); });

								}
								else
								{
									//signal to reexecute
									Task.Run(async () => { await ba.SendingGC.DoWrite(msg.Bytes); });
								}
								break;
							}
						}
						ba.MessagesToSend.RemoveAll(m => m.Return == 0);
					}
				}
				else
				{
					if (addr == 0)
					{
						//base info
					}
					else
					{
						//collar info
						switch ((byte)pq.Header.Command)
						{
							case (byte)BLEModels.Packet.PacketType.ConnectionInfo:
								string unitid = values.First(v => v.Item1 == "UnitId").Item2;
								var hwid = int.Parse(unitid);
								var b = collars.Find(c => c.HWId == hwid);
								b.IsConnected = true;
								CollarStatus bs = new CollarStatus
								{
									CollarNumber = b.CollarNumber,
									BaseNumber = bases.FirstOrDefault(a => a.HWId == HWId).BaseNumber,
									IsConnected = b.IsConnected,
									ConnectedTo = "Me",
									IsGPSConnected = false,
									Battery = 0,
									Radio = 0
								};
								MessagingCenter.Send<IBLEService, CollarStatus>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString(), bs);
								break;
							case (byte)BLEModels.Packet.PacketType.CollarStatus:
								string collarn = values.First(v => v.Item1 == "CollarNumber").Item2;
								var collarnumber = byte.Parse(collarn);
								var co = collars.Find(c => c.CollarNumber == collarnumber);
								co.IsGPSConnected = !bool.Parse(values.First(v => v.Item1 == "GpsFail").Item2);
								co.Radio = bool.Parse(values.First(v => v.Item1 == "LoraFail").Item2) ? 0 : 100;
								CollarStatus cs = new CollarStatus
								{
									CollarNumber = co.CollarNumber,
									BaseNumber = bases.FirstOrDefault(a => a.HWId == HWId).BaseNumber,
									IsConnected = true,
									ConnectedTo = "Me",
									IsGPSConnected = co.IsGPSConnected,
									Battery = 0,
									Radio = co.Radio
								};
								MessagingCenter.Send<IBLEService, CollarStatus>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString(), cs);
								break;
							case (byte)BLEModels.Packet.PacketType.GpsPoint:
								GPSPoint point = new GPSPoint
								{
									CollarNumber = byte.Parse(values.First(v => v.Item1 == "CollarNumber").Item2),
									CreatedDate = UnixTimestampToDateTime(values.First(v => v.Item1 == "Epoch").Item2),
									Latitude = double.Parse(values.First(v => v.Item1 == "Latitude").Item2) / 10000000f,
									Longitude = double.Parse(values.First(v => v.Item1 == "Longitude").Item2) / 10000000f
								};
								MessagingCenter.Send<IBLEService, GPSPoint>(this, MessagingCenterService.Items.UpdateCollarGPS.ToString(), point);
								break;
							default:
								break;
						}
					}
				}
			}
			catch (Exception e)
			{
			}
		}

		private void UpdateLastMessage(string HWId)
		{
			var ba = bases.FirstOrDefault(b => b.HWId == HWId);
			if (ba != null)
			{
				ba.LastMessage = DateTime.Now;
			}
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

		private async Task SendCollars(BLEModels.ConnectedBLEDevice device, List<BLEModels.Collar> b)
		{
			if (device.SendingGC.Characteristic.CanWrite())
			{
				Console.WriteLine($"Sending collars");
				foreach (BLEModels.Collar collar in b)
				{					
					byte[] bytes = BLEModels.Packet.PacketHelper.BuildCollar(collar);
					//or add to messages to send
					//await device.SendingGC.DoWrite(bytes);
					await SendMessageAsync(device, bytes, BLEModels.Packet.PacketType.InitCollar, collar.CollarNumber,0);
				}
				Console.WriteLine($"Collars sent");
			}
		}

		private async Task SendDownloadFileAsync(string path)
		{
			Console.WriteLine($"Sending file");
            var index = (path.IndexOf("type") + 5);
            var length = 1;
            BLEModels.Packet.FileDescriptorType fileDescriptor = BLEModels.Packet.FileDescriptorType.CollarConfig; // (BLEModels.Packet.FileDescriptorType) byte.Parse(path.Substring(index, length));

            List<BLEModels.MessageToSend> listBytes = BLEModels.Packet.PacketHelper.BuildFile(path, fileDescriptor);
			foreach (BLEModels.ConnectedBLEDevice d in devicesBLE)
			{
				BLEModels.GattCharacteristic gc = d.SendingGC;
				foreach (BLEModels.MessageToSend msg in listBytes) {
					//or add to messages to send
					//await gc.DoWrite(bytes);
					await SendMessageAsync(d, msg.Bytes, (BLEModels.Packet.PacketType)msg.Command, msg.CollarNumber, (byte)msg.Index);
				}
			}
			Console.WriteLine($"file sent");
		}

		private async Task SendRequest(BLEModels.ConnectedBLEDevice d, List<BLEModels.Collar> b, byte command, byte param1, byte param2)
		{
			if (d.SendingGC.Characteristic.CanWrite())
			{
				foreach (BLEModels.Collar collar in b)
				{
					BLEModels.Packet.Packet p = new BLEModels.Packet.Packet(BLEModels.Packet.PacketType.Query)
					{
						Data = new BLEModels.Packet.QueryStruct
						{
							CollarNumber = collar.CollarNumber,
							Command = command,
							Param1 = param1,
							Param2 = param2
						}
					};
					byte[] bytes = p.Serialize();
					await SendMessageAsync(d, bytes, BLEModels.Packet.PacketType.Query, collar.CollarNumber,0);
				}
			}
		}

		private async Task SendMessageAsync(BLEModels.ConnectedBLEDevice device, byte[] bytes, BLEModels.Packet.PacketType command, byte collarnumber, byte index)
		{
            device.MessagesToSend.Add(new BLEModels.MessageToSend()
            {
                MessageId = device.MessagesToSend.Count + 1,
                Bytes = bytes,
                Command = (byte)command,
                CollarNumber = collarnumber,
                Index = index
            });
            if (device.MessagesToSend.Count == 1)
            await device.SendingGC.DoWrite(bytes);
		}

		private int bleActive = 60;
		private int bleSleep = 300;
		private bool mustStop = false;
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
		IDisposable scanSubscribe;
		const int bleStop = 0;
		const int bleNotScanning = 1;
		const int bleScanning = 2;

		public void Scan()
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
										if (devicesBLE.FirstOrDefault(d => d.Name == device.Name) == null && device.IsDisconnected())
										{
											ConnectionConfig config = new ConnectionConfig
											{
												AutoConnect = true,
												AndroidConnectionPriority = ConnectionPriority.High
											};

											device.Connect(config);

											var connectedDevice = new BLEModels.ConnectedBLEDevice
											{
												Name = device.Name,
                                                MessagesToSend = new List<BLEModels.MessageToSend>()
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
	}
}
