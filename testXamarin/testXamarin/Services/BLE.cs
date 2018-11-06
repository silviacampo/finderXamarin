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
            MessagingCenter.Send<IBLEService, List<string>>(this, MessagingCenterService.Items.BLEDiscoverDevices.ToString(), devicesBLE.Select(d=>d.Name).ToList());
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
                    if (DeviceInfo.Platform == "Android")
                        CrossBleAdapter.Current.SetAdapterState(true);

					whenstatuschangedSubscribe = CrossBleAdapter.Current.WhenStatusChanged().Subscribe(observer =>
                    {
                        if (observer == AdapterStatus.PoweredOn) //Unknown, Resetting, Unsupported, Unauthorized, PoweredOff, PoweredOn
                    {
                            Scan();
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
					}
				});

                MessagingCenter.Subscribe<IWebSocketService, Collar>(this, MessagingCenterService.Items.NewCollar.ToString(), (obj, item) =>
                {
                    BLEModels.Collar b = BLEModels.Collar.FromModelCollar(item as Collar);
                    collars.Add(b);
					foreach (var dev in devicesBLE) {
						Task.Run(async () => { await SendCollars(dev.SendingGC, new List<BLEModels.Collar>() { b }); });
					}					
                });

                MessagingCenter.Subscribe<IWebSocketService, CollarStatus>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString(), (obj, item) =>
                {
                    CollarStatus b = item as CollarStatus;
                    var found = collars.FirstOrDefault(x => x.CollarNumber == b.CollarNumber);
                    found.IsConnected = b.IsConnected;
				});

                MessagingCenter.Subscribe<IWebSocketService, int>(this, MessagingCenterService.Items.RemoveCollar.ToString(), (obj, item) =>
                {
                    var found = collars.FirstOrDefault(x => x.CollarNumber == item);
                    collars.Remove(found);
                });
            }
        }

        private async Task LoadItems()
        {
			bases = new List<BLEModels.Base>();
			foreach (Base mb in (await _baseDataStore.GetItemsAsync(true)).ToList()) {
				BLEModels.Base bb = BLEModels.Base.FromModelBase(mb);
				bases.Add(bb);
			}
            collars = new List<BLEModels.Collar>();
			foreach (Collar mc in (await _collarDataStore.GetItemsAsync(true)).ToList()) {
				BLEModels.Collar bc = BLEModels.Collar.FromModelCollar(mc);
				collars.Add(bc);
			}
        }

        private void AttachHandlers(IDevice device, BLEModels.ConnectedBLEDevice connectedDevice)
        {
           connectedDevice.WhenconnectedSubscribe = device.WhenConnected().Subscribe(obs =>
            {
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
                if (characteristic.Uuid.ToString() == receivingCharacteristic)
                {
					connectedDevice.ReceivingGC = new BLEModels.GattCharacteristic(characteristic);
					Listen(connectedDevice.ReceivingGC, device.Name);					
				}
                if (characteristic.Uuid.ToString() == sendingCharacteristic)
                {
					connectedDevice.SendingGC = new BLEModels.GattCharacteristic(characteristic);
                    ListenReception(connectedDevice.SendingGC, device.Name);
					Task.Run(async () =>{ await SendCollars(connectedDevice.SendingGC, collars); await Sendtest(connectedDevice.SendingGC); });					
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
					HandleMessages(obj.Data);
				});
			}
		}

		private void HandleMessages(byte[] data)
		{
            try {
                byte[] bytes = data;
                var pq = Packet.Packet.DeserializeAndValidate(bytes);
                var values = new List<Tuple<string, string>>();
                values = pq.GetValues();
                byte addr = pq.GetCollar();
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
                                Packet.ConnectionInfo connectionInfo = (Packet.ConnectionInfo)pq;
								List<Tuple<string, string>> connectioninfovalues = connectionInfo.GetValues();
								string unitid = connectioninfovalues.First(v => v.Item1 == "UnitID").Item2;
								var hwid = int.Parse(unitid);
                                var b = collars.Find(c => c.HWId == hwid);
                                b.IsConnected = true;
                                CollarStatus bs = new CollarStatus
                                {
                                    CollarNumber = b.CollarNumber,
                                    IsConnected = b.IsConnected,
                                    ConnectedTo = "Me",
                                    IsGPSConnected = false,
                                    Battery = 0,
                                    Radio = 0
                                };
                                MessagingCenter.Send<IBLEService, CollarStatus>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString(), bs);
                                break;
						case (byte)BLEModels.Packet.PacketType.CollarStatus:
							Packet.CollarStatus collarStatus = (Packet.CollarStatus)pq;
							List<Tuple<string, string>> collarstatusvalues = collarStatus.GetValues();
							string collarn = collarstatusvalues.First(v => v.Item1 == "CollarNumber").Item2;
							var collarnumber = byte.Parse(collarn);
							var co = collars.Find(c => c.CollarNumber == collarnumber);
							co.IsGPSConnected = !bool.Parse(collarstatusvalues.First(v => v.Item1 == "GpsFail").Item2);
							co.Radio = bool.Parse(collarstatusvalues.First(v => v.Item1 == "LoraFail").Item2)? 0: 100;
							CollarStatus cs = new CollarStatus
							{
								CollarNumber = co.CollarNumber,
								IsConnected = true,
								ConnectedTo = "Me",
								IsGPSConnected = co.IsGPSConnected,
								Battery = 0,
								Radio = co.Radio
							};
							MessagingCenter.Send<IBLEService, CollarStatus>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString(), cs);
							break;
						case (byte)BLEModels.Packet.PacketType.GpsPoint:
							Packet.GpsPoint gpspoint = (Packet.GpsPoint)pq;
							List<Tuple<string, string>> gpspointvalues = gpspoint.GetValues();
							GPSPoint point = new GPSPoint
							{
								CollarNumber = byte.Parse(gpspointvalues.First(v => v.Item1 == "CollarNumber").Item2),
								CreatedDate = DateTime.Parse(gpspointvalues.First(v => v.Item1 == "Epoch").Item2),
								Latitude = double.Parse(gpspointvalues.First(v => v.Item1 == "Latitude").Item2),
								Longitude = double.Parse(gpspointvalues.First(v => v.Item1 == "Longitude").Item2)
							};
							MessagingCenter.Send<IBLEService, GPSPoint>(this, MessagingCenterService.Items.UpdateCollarGPS.ToString(), point);
							break;
						default:
                                break;
                        }
                }
            } catch (Exception e) {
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

        private async Task SendCollars(BLEModels.GattCharacteristic gc, List<BLEModels.Collar> b)
		{
			if (gc.Characteristic.CanWrite())
			{
				var test = gc.Characteristic.CanIndicate();
				var test1 = gc.Characteristic.CanWriteWithResponse();
				foreach (BLEModels.Collar collar in b) {
					Packet.Payload.UnlockBleStruct css = new Packet.Payload.UnlockBleStruct
					{
						CollarNumber = collar.CollarNumber,
						UnitId = collar.HWId,
						Hash = 0
					};
					Packet.UnlockBle pcs = new Packet.UnlockBle
					{
						data = css
					};
					byte[] bytes = pcs.Serialize();
					await gc.DoWrite(bytes);
				}
			}
		}

		private async Task Sendtest(BLEModels.GattCharacteristic gc)
		{
			if (gc.Characteristic.CanWrite())
			{
				Packet.Payload.GpsPointStruct css = new Packet.Payload.GpsPointStruct
				{
					CollarNumber = 1,
					Latitude = 455130250,
					Longitude = -737208630,
					Epoch = (uint)DateTime.Now.Ticks
				};
				Packet.GpsPoint pcs = new Packet.GpsPoint
				{
					data = css
				};
				byte[] bytes = pcs.Serialize();
				gc.Characteristic.Write(bytes).Timeout(TimeSpan.FromSeconds(2)).Subscribe(observer => { });

				Device.StartTimer(TimeSpan.FromSeconds(bleSleep), loop);
				bool loop()
				{
					Packet.Payload.GpsPointStruct css1 = new Packet.Payload.GpsPointStruct
					{
						CollarNumber = 1,
						Latitude = 455130250,
						Longitude = -737208630,
						Epoch = (uint)DateTime.Now.Ticks
					};
					Packet.GpsPoint pcs1 = new Packet.GpsPoint
					{
						data = css1
					};
					byte[] bytes1 = pcs1.Serialize();
					gc.Characteristic.Write(bytes1).Timeout(TimeSpan.FromSeconds(2)).Subscribe(observer => { });

					return true;
				}
			}
		}

		private async Task SendRequest(BLEModels.GattCharacteristic gc, List<BLEModels.Collar> b, byte command, byte param1, byte param2)
		{
			if (gc.Characteristic.CanWrite())
			{
				foreach (BLEModels.Collar collar in b)
				{
					Packet.Payload.QueryStruct css = new Packet.Payload.QueryStruct
					{
						CollarNumber = collar.CollarNumber,
						Command = command,
						Param1 = param1,
						Param2 = param2
					};
					Packet.Query pcs = new Packet.Query
					{
						data = css
					};
					byte[] bytes = pcs.Serialize();
					await gc.DoWrite(bytes);
				}
			}
		}

		private int bleActive = 30;
		private int bleSleep = 60;
        private bool mustStop = false;
        public void Start()
        {
            Scan();
			Task.Run(async () => {
				await Task.Delay(bleActive * 1000);
				CrossBleAdapter.Current.StopScan();
				scanSubscribe.Dispose();
				MessagingCenter.Send<object, int>(this, MessagingCenterService.Items.BLEStatus.ToString(), bleNotScanning);
			});
			Device.StartTimer(TimeSpan.FromSeconds(bleSleep), loop);
			bool loop()
			{
				Scan();
				Task.Run(async () => {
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
		const int bleScanning =2;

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
                                            if (devicesBLE.FirstOrDefault(d=>d.Name == device.Name) == null && device.IsDisconnected())
                                            {
                                                ConnectionConfig config = new ConnectionConfig
                                                {
                                                    AutoConnect = true,
                                                    AndroidConnectionPriority = ConnectionPriority.High
                                                };

                                                device.Connect(config);

												var connectedDevice = new BLEModels.ConnectedBLEDevice
												{
													Name = device.Name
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
					scanSubscribe.Dispose();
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

        public bool IsScanning()
        {
            return CrossBleAdapter.Current.IsScanning;
        }
    }
}
