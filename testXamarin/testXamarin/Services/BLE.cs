using Newtonsoft.Json;
using Plugin.BluetoothLE;
using System;
using System.Collections.Generic;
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
		public static List<Base> bases; //baseNumber, HWId, IsConnected
		public static List<Collar> collars; //collarNumber, HWId, baseNumber, IsConnected
		public static List<IDevice> devicesBLE;
		IDataStore<Base> _baseDataStore;
		IDataStore<Collar> _collarDataStore;

		private static bool wssConnected;

		public BLEService(IDataStore<Base> baseDataStore, IDataStore<Collar> collarDataStore)
		{
			if (devicesBLE == null)
				devicesBLE = new List<IDevice>();

			_baseDataStore = baseDataStore;
			_collarDataStore = collarDataStore;

			LoadItems();

			MessagingCenter.Subscribe<IWebSocketService, List<Base>>(this, MessagingCenterService.Items.StoreBases.ToString(), (obj, items) =>
			{
				bases = items;
			});

			MessagingCenter.Subscribe<IWebSocketService, Base>(this, MessagingCenterService.Items.NewBase.ToString(), (obj, item) =>
			{
				Base b = item as Base;
				bases.Add(b);
			});

			MessagingCenter.Subscribe<IWebSocketService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), (obj, item) =>
			{
				BaseStatus bc = item as BaseStatus;
				var found = bases.FirstOrDefault(x => x.BaseNumber == bc.BaseNumber);
				found.IsConnected = bc.IsConnected;
			});

			MessagingCenter.Subscribe<IWebSocketService, int>(this, MessagingCenterService.Items.RemoveBase.ToString(), (obj, item) =>
			{
				var found = bases.FirstOrDefault(x => x.BaseNumber == item);
				bases.Remove(found);
			});

			MessagingCenter.Subscribe<IWebSocketService, List<Collar>>(this, MessagingCenterService.Items.StoreCollars.ToString(), (obj, items) =>
			{
				collars = items;
			});

			MessagingCenter.Subscribe<IWebSocketService, Collar>(this, MessagingCenterService.Items.NewCollar.ToString(), (obj, item) =>
			{
				Collar b = item as Collar;
				collars.Add(b);
			});

			MessagingCenter.Subscribe<IWebSocketService, CollarStatus>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString(), (obj, item) =>
			{
				try
				{
					CollarStatus b = item as CollarStatus;
					var found = collars.FirstOrDefault(x => x.CollarNumber == b.CollarNumber);
					found.IsConnected = b.IsConnected;
				}
				catch (Exception e)
				{
				}

			});

			MessagingCenter.Subscribe<IWebSocketService, int>(this, MessagingCenterService.Items.RemoveCollar.ToString(), (obj, item) =>
			{
				var found = collars.FirstOrDefault(x => x.CollarNumber == item);
				collars.Remove(found);
			});
		}

		private async Task LoadItems()
		{
			bases = (await _baseDataStore.GetItemsAsync(true)).ToList();
			collars = (await _collarDataStore.GetItemsAsync(true)).ToList();
		}

		public void Start()
		{
			try
			{
				if (CrossBleAdapter.Current != null)
				{
                    if (DeviceInfo.Platform != "iOS")
                        CrossBleAdapter.Current.SetAdapterState(true);
					if (!CrossBleAdapter.Current.IsScanning)
					{
                        CrossBleAdapter.Current.WhenStatusChanged().Subscribe(observer => 
                        {
                            if (CrossBleAdapter.Current.Status != AdapterStatus.Unknown)
                            {
                                var scan = CrossBleAdapter.Current.Scan();
                                scan.Subscribe(scanResult =>
                                {
                                    try
                                    {
                                        if (bases != null)
                                            if (scanResult.Device.Name != null)
                                                // Once finding the device/scanresult you want
                                                if (bases.Exists(c => c.HWId == scanResult.Device.Name))
                                                {
                                                    var device = scanResult.Device;
                                                    if (!devicesBLE.Contains(device))
                                                    {
                                                        device.Connect();

                                                        devicesBLE.Add(device);

                                                        var b = bases.Find(c => c.HWId == scanResult.Device.Name);
                                                        b.IsConnected = true;
                                                        BaseStatus bs = new BaseStatus
                                                        {
                                                            BaseNumber = b.BaseNumber,
                                                            IsConnected = b.IsConnected,
                                                            IsCharging = false,
                                                            IsPlugged = false,
                                                            Battery = 0,
                                                            HasBattery = false,
                                                            Radio = 0
                                                        };
                                                        MessagingCenter.Send<IBLEService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), bs);

                                                        device.WhenDisconnected().Subscribe(obs =>
                                                        {
                                                            devicesBLE.Remove(device);
                                                            b.IsConnected = false;
                                                            BaseStatus bst = new BaseStatus
                                                            {
                                                                BaseNumber = b.BaseNumber,
                                                                IsConnected = b.IsConnected,
                                                                IsCharging = false,
                                                                IsPlugged = false,
                                                                Battery = 0,
                                                                HasBattery = false,
                                                                Radio = 0
                                                            };
                                                            MessagingCenter.Send<IBLEService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), bst);
                                                            //rescan
                                                    if (!bases.TrueForAll(a => a.IsConnected) && !CrossBleAdapter.Current.IsScanning)
                                                            {
                                                                scan = CrossBleAdapter.Current.Scan();
                                                            }
                                                        });
                                                        //device.WhenAnyCharacteristicDiscovered().Subscribe( characteristic =>
                                                        //{
                                                        //  GattCharacteristic gc = new GattCharacteristic(characteristic);
                                                        //  if (characteristic.CanRead())
                                                        //  {
                                                        //      gc.DoReadAsync();
                                                        //  }
                                                        //  if (characteristic.CanWrite()) {
                                                        //      byte[] bytes = new byte[] { 1, 0, 1 };
                                                        //      gc.DoWrite(bytes);
                                                        //  }
                                                        //  if (characteristic.CanNotify()) {
                                                        //      gc.ToggleNotify();
                                                        //  }
                                                        //  //var result = await characteristic.Read(); // use result.Data to see response



                                                        //  //characteristic.EnableNotifications();
                                                        //  //characteristic.WhenNotificationReceived().Subscribe(newresult =>
                                                        //  //{
                                                        //      //var test5 = result.Data;
                                                        //      //Services.BackGroundSync backGroundTask = new Services.BackGroundSync();
                                                        //      //backGroundTask.UpdateCollarGPS();                                         
                                                        //  //});
                                                        //});

                                                        if (bases.TrueForAll(a => a.IsConnected))
                                                        {
                                                            CrossBleAdapter.Current.StopScan();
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
                               
                        }
                                                                            );

						
					}

					var test1 = CrossBleAdapter.Current.Status;
					var test3 = CrossBleAdapter.Current.IsScanning;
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
	}
}
