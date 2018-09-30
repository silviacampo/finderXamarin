using Plugin.BluetoothLE;
using System;
using System.Collections.Generic;
using System.Text;
using testXamarin.Models;
using Xamarin.Forms;

namespace testXamarin.Services
{
	public class BLEService: IBLEService
	{
		public static List<Base> basesAvailable;
		public static List<Collar> collarsAvailable;
		public static List<IDevice> devicesConnected;
		private static bool wssConnected;
		

		public void Start()
		{
			if (devicesConnected == null)
				devicesConnected = new List<IDevice>();
			try
			{
				if (CrossBleAdapter.Current != null)
				{
					CrossBleAdapter.Current.SetAdapterState(true);
					if (!CrossBleAdapter.Current.IsScanning)
					{
						var scan = CrossBleAdapter.Current.Scan();
						scan.Subscribe(scanResult =>
						{
							try
							{
								// Once finding the device/scanresult you want
								if (basesAvailable.Exists(c=>c.Name == scanResult.Device.Name))
								{
									var device = scanResult.Device;
									var b = basesAvailable.Find(c => c.Name == scanResult.Device.Name);
									device.Connect();
									//notify interface
									if (!devicesConnected.Contains(device))
									{
										devicesConnected.Add(device);
										b.IsConnected = true;
										//BackGroundSync.UpdateDevicesConnected(b);
										if (basesAvailable.Count == devicesConnected.Count)
										{
											CrossBleAdapter.Current.StopScan();
										}
									}
									device.WhenDisconnected().Subscribe(observer =>
									{
										//notify interface
										devicesConnected.Remove(device);
										b.IsConnected = false;
										//BackGroundSync.UpdateDevicesConnected(b);
										//rescan

									}
									);
									device.WhenAnyCharacteristicDiscovered().Subscribe(characteristic =>
									{
										// read, write, or subscribe to notifications here
										var result = characteristic.Read(); // use result.Data to see response

										byte[] bytes = new byte[] { 1, 0, 1 };
										characteristic.Write(bytes);

										characteristic.EnableNotifications();
										characteristic.WhenNotificationReceived().Subscribe(newresult =>
										{
											//var test5 = result.Data;
											//Services.BackGroundSync backGroundTask = new Services.BackGroundSync();
											//backGroundTask.UpdateCollarGPS();											
										});
									});
								}
							}
							catch (Exception e)
							{
								var testerror = e.Message;
							}


						});
					}

					var test1 = CrossBleAdapter.Current.Status;
					var test3 = CrossBleAdapter.Current.IsScanning;
				}
			}
			catch (Exception e)
			{
			}
		}

		public void Stop() {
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
			if (devicesConnected == null)
			{
				//foreach (var d in devicesConnected)
				//{
					// write de changement in a characteristic
				//}
			}
		}
	}
}
