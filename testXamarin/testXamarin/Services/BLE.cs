using Plugin.BluetoothLE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Linq;
using System.Threading.Tasks;
using testXamarin.Models;
using Xamarin.Forms;

namespace testXamarin.Services
{
	public partial class BLEService : BaseComService, IBLEService
	{
		private string receivingCharacteristic = GlobalService.ReceivingCharacteristicName;
		private string sendingCharacteristic = GlobalService.SendingCharacteristicName;
		private int bleActive = GlobalService.BleActive;
		private int bleSleep = GlobalService.BleSleep;
		private bool mustStop = false;

		IDisposable whenstatuschangedSubscribe;
		IDisposable scanSubscribe;

		const int bleStop = 0;
		const int bleNotScanning = 1;
		const int bleScanning = 2;

		public BLEService(IDataStore<Base> baseDataStore, IDataStore<Collar> collarDataStore, IDownloadFileService downloadFileService) : base()
		{
			if (_baseDataStore == null){
				InitServices(baseDataStore, collarDataStore, downloadFileService);

				if (CrossBleAdapter.Current != null)
				{
					if (Device.RuntimePlatform == Device.Android)
						CrossBleAdapter.Current.SetAdapterState(true);

					whenstatuschangedSubscribe = CrossBleAdapter.Current.WhenStatusChanged().Subscribe(observer =>
					{
                        logger.Debug($"BLE adapter status {observer}");
                        if (observer == AdapterStatus.PoweredOn) //Unknown, Resetting, Unsupported, Unauthorized, PoweredOff, PoweredOn
                        {
                            Scan();
                        }
                        else {
                            MessagingCenter.Send<object, int>(this, MessagingCenterService.Items.BLEStatus.ToString(), bleStop);

                        }
					});
				}
			}
		}

		public override void Start()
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
					scanSubscribe?.Dispose();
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
										if (connectedBases.FirstOrDefault(d => d.HWId == device.Name) == null && device.IsDisconnected())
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
											connectedBases.Add(connectedDevice);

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

		public override void Stop()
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
					foreach (var device in connectedBases)
					{
						((BLEModels.ConnectedBLEDevice)device).Remove();
					}
					connectedBases.Clear();
				}
			}
			catch (Exception e)
			{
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

		private void AttachHandlers(IDevice device, BLEModels.ConnectedBLEDevice connectedDevice)
		{
			connectedDevice.WhenconnectedSubscribe = device.WhenConnected().Subscribe(obs =>
			{
                logger.Debug($"Connected {obs.Name}");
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
                logger.Debug($"Disconnected {obs.Name}");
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
                logger.Debug($"Found characteristic {device.Name}");
				if (characteristic.Uuid.ToString() == receivingCharacteristic)
				{
                    logger.Debug($"Found receiving characteristic {device.Name}");
					connectedDevice.ReceivingGC = new BLEModels.GattCharacteristic(characteristic);
					Listen(connectedDevice.ReceivingGC, device.Name);
				}
				if (characteristic.Uuid.ToString() == sendingCharacteristic)
				{
                    logger.Debug($"Found sending characteristic {device.Name}");
					connectedDevice.SendingGC = new BLEModels.GattCharacteristic(characteristic);
					ListenReception(connectedDevice.SendingGC, device.Name);
					Task.Run(async () => {
						if (connectedDevice.MessagesToSend.Count > 0)
						{
							await WriteMessageAsync(connectedDevice);
                            logger.Debug($"message {connectedDevice.MessagesToSend[0].MessageId} sent for characteristic discovered");
                            logger.Debug($"{connectedDevice.MessagesToSend.Count} messages in queue");
						}
						await SendCollarsAsync(connectedDevice, collars);
						await SendGetFileLastVersion(connectedDevice);
					});
				}
			});
		}
	}
}
