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

		public BLEService(IDataStore<Base> baseDataStore, IDataStore<Collar> collarDataStore, IDownloadFileService downloadFileService, ILogManager logManager) : base()
		{
			if (_baseDataStore == null){
				InitServices(baseDataStore, collarDataStore, downloadFileService, logManager);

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
                            MessagingCenter.Send<IBaseComService, int>(this, MessagingCenterService.Items.BLEStatus.ToString(), bleStop);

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
				MessagingCenter.Send<IBaseComService, int>(this, MessagingCenterService.Items.BLEStatus.ToString(), bleNotScanning);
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
					MessagingCenter.Send<IBaseComService, int>(this, MessagingCenterService.Items.BLEStatus.ToString(), bleNotScanning);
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
					MessagingCenter.Send<IBaseComService, int>(this, MessagingCenterService.Items.BLEStatus.ToString(), bleScanning);
					scanSubscribe = scan.Subscribe(scanResult =>
					{
						try
						{
							if (bases != null)
								if (scanResult.Device.Name != null)
									if (bases.Exists(c => c.HWId.ToString() == scanResult.Device.Name))
									{
										IDevice device = scanResult.Device;
										if (connectedBases.FirstOrDefault(d => d.HWId.ToString() == device.Name) == null && device.IsDisconnected())
										{
											ConnectionConfig config = new ConnectionConfig
											{
												AutoConnect = true,
												AndroidConnectionPriority = ConnectionPriority.High
											};

											device.Connect(config);
											uint.TryParse(device.Name, out uint hwid);
											var connectedDevice = new BLEModels.ConnectedBLEDevice
											{
												HWId = hwid,
												MessagesToSend = new List<BLEModels.Packet.MessageToBase>()
											};
											connectedBases.Add(connectedDevice);

											AttachHandlers(device, connectedDevice);

											if (bases.TrueForAll(a => a.IsConnected))
											{
												CrossBleAdapter.Current.StopScan();
												MessagingCenter.Send<IBaseComService, int>(this, MessagingCenterService.Items.BLEStatus.ToString(), bleNotScanning);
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
					MessagingCenter.Send<IBaseComService, int>(this, MessagingCenterService.Items.BLEStatus.ToString(), bleScanning);
				}
				else
				{
					MessagingCenter.Send<IBaseComService, int>(this, MessagingCenterService.Items.BLEStatus.ToString(), bleNotScanning);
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
					MessagingCenter.Send<IBaseComService, int>(this, MessagingCenterService.Items.BLEStatus.ToString(), bleStop);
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
				logger.Error("BLEService - Stop: " + e.Message);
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
				BroadcastBaseConnectionStatus(uint.Parse(obs.Name), true);
			});

			connectedDevice.WhendisconnectedSubscribe = device.WhenDisconnected().Subscribe(obs =>
			{
				BroadcastBaseConnectionStatus(uint.Parse(obs.Name), false);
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
						await SendHoldMessagesAsync(holdMessagesFlag);
						await SendCollarsAsync(connectedDevice, collars);
						await SendGetFileLastVersion(connectedDevice);
					});
				}
			});
		}
	}
}
