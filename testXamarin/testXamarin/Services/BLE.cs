using Newtonsoft.Json;
using Plugin.BluetoothLE;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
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
        public static ObservableCollection<string> devicesBLE;
        IDataStore<Base> _baseDataStore;
        IDataStore<Collar> _collarDataStore;

        private static bool wssConnected;

        public const string receivingCharacteristic = "0000ffe2-0000-1000-8000-00805f9b34fb";
        public const string sendingCharacteristic = "0000ffe1-0000-1000-8000-00805f9b34fb";

		GattCharacteristic receivingGC;
		GattCharacteristic sendingGC;

		private void DevicesBLE_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            Console.WriteLine($"discover devices change {devicesBLE.Count()}");
            MessagingCenter.Send<IBLEService, List<string>>(this, MessagingCenterService.Items.BLEDiscoverDevices.ToString(), devicesBLE.ToList());
        }

        public BLEService(IDataStore<Base> baseDataStore, IDataStore<Collar> collarDataStore)
        {
            if (devicesBLE == null)
            {
                devicesBLE = new ObservableCollection<string>();
                devicesBLE.CollectionChanged += DevicesBLE_CollectionChanged;

                _baseDataStore = baseDataStore;
                _collarDataStore = collarDataStore;

                LoadItems();

                if (CrossBleAdapter.Current != null)
                {
                    if (DeviceInfo.Platform == "Android")
                        CrossBleAdapter.Current.SetAdapterState(true);

                    CrossBleAdapter.Current.WhenStatusChanged().Subscribe(observer =>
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
					Task.Run(async () => { await SendCollars(sendingGC, new List<BLEModels.Collar>() { b });});
					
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

        private void AttachHandlers(IDevice device)
        {
            device.WhenConnected().Subscribe(obs =>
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

            device.WhenDisconnected().Subscribe(obs =>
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

			device.WhenAnyCharacteristicDiscovered().Subscribe(characteristic =>
            {
                if (characteristic.Uuid.ToString() == receivingCharacteristic)
                {
					receivingGC = new GattCharacteristic(characteristic);
					if (characteristic.CanNotifyOrIndicate())
                    {
						characteristic.EnableNotifications(true);
						characteristic.RegisterAndNotify(true).Subscribe(res =>
						{
							byte[] test = res.Data;
							Packet.UnlockBle pcs = new Packet.UnlockBle();
							pcs.DeserializePayload(test);

						});
						characteristic.WhenNotificationReceived().Subscribe(res =>
						{
							byte[] test = res.Data;
							Packet.UnlockBle pcs = new Packet.UnlockBle();
							pcs.DeserializePayload(test);

						});
					}
				}
                if (characteristic.Uuid.ToString() == sendingCharacteristic)
                {
					sendingGC = new GattCharacteristic(characteristic);
					if (characteristic.CanNotifyOrIndicate())
					{
						characteristic.EnableNotifications(true);
						characteristic.RegisterAndNotify(true).Subscribe(res =>
						{
							byte[] test = res.Data;
							Packet.UnlockBle pcs = new Packet.UnlockBle();
							pcs.DeserializePayload(test);

						});
						characteristic.WhenNotificationReceived().Subscribe(res =>
						{
							byte[] test = res.Data;
							Packet.UnlockBle pcs = new Packet.UnlockBle();
							pcs.DeserializePayload(test);

						});
					}
					Task.Run(async () =>{ await SendCollars(sendingGC, collars);});
				}

                if (characteristic.Service.Description == "Generic Access")
                {
					GattCharacteristic gc = new GattCharacteristic(characteristic);
					if (characteristic.CanRead())
                    {
                        //gc.DoRead();
                    }
                }
            });
        }

		private async Task SendCollars(GattCharacteristic gc, List<BLEModels.Collar> b)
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
					byte[] bytes = pcs.SerializePayload();
					await gc.DoWrite(bytes);
				}
				//string collarStr = JsonConvert.SerializeObject(b);
				//byte[] bytes = Encoding.UTF8.GetBytes(collarStr);
				//gc.DoWrite(bytes);
			}
		}

		private int bleSleep = 30;
        private bool mustStop = false;
        public void Start()
        {
            Scan();
            Device.StartTimer(TimeSpan.FromSeconds(bleSleep), loop);
            bool loop()
            {
                Scan();
                return !mustStop;
            }
        }

        public void Scan()
        {
            try
            {
                if (CrossBleAdapter.Current != null && CrossBleAdapter.Current.Status == AdapterStatus.PoweredOn && !CrossBleAdapter.Current.IsScanning)
                    {
                        var scan = CrossBleAdapter.Current.Scan();
                        MessagingCenter.Send<object, bool>(this, MessagingCenterService.Items.BLEStatus.ToString(), true);
                        scan.Subscribe(scanResult =>
                        {
                            try
                            {
                                if (bases != null)
                                    if (scanResult.Device.Name != null)
                                        if (bases.Exists(c => c.HWId == scanResult.Device.Name))
                                        {
                                            IDevice device = scanResult.Device;
                                            if (!devicesBLE.Contains(device.Name) && device.IsDisconnected())
                                            {
                                                ConnectionConfig config = new ConnectionConfig
                                                {
                                                    AutoConnect = true,
                                                    AndroidConnectionPriority = ConnectionPriority.High
                                                };

                                                device.Connect(config);

                                                devicesBLE.Add(device.Name);

                                                AttachHandlers(device);

                                                if (bases.TrueForAll(a => a.IsConnected))
                                                {
                                                    CrossBleAdapter.Current.StopScan();
                                                    MessagingCenter.Send<object, bool>(this, MessagingCenterService.Items.BLEStatus.ToString(), false);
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
                        MessagingCenter.Send<object, bool>(this, MessagingCenterService.Items.BLEStatus.ToString(), true);
                    }
                    else
                    {
                        MessagingCenter.Send<object, bool>(this, MessagingCenterService.Items.BLEStatus.ToString(), false);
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
                    MessagingCenter.Send<object, bool>(this, MessagingCenterService.Items.BLEStatus.ToString(), false);
                    List<IDevice> devices = CrossBleAdapter.Current.GetConnectedDevices().ToList();
                    foreach (var device in devices)
                    {
                        device.CancelConnection();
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
