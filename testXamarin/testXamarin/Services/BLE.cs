using Plugin.BluetoothLE;
using System;
using System.Collections.Generic;
using System.Text;

namespace testXamarin.Services
{
    public class BLE
    {
        public static List<string> devicesAvailable;
        public static List<IDevice> devicesConnected;

        public static void Start() {
            if (devicesConnected == null)
                devicesConnected = new List<IDevice>();
			
            if (CrossBleAdapter.Current != null)
            {
                CrossBleAdapter.Current.SetAdapterState(true);           
                if (!CrossBleAdapter.Current.IsScanning) {
                    var scan = CrossBleAdapter.Current.Scan();
                    scan.Subscribe(scanResult =>
                    {
                        try
                        {
                            // Once finding the device/scanresult you want
                            if (devicesAvailable.Contains(scanResult.Device.Name))
                            {
                                var device = scanResult.Device;
                                device.Connect();
                                //notify interface
                                if (!devicesConnected.Contains(device))
                                {
                                    devicesConnected.Add(device);
                                    if (devicesAvailable.Count == devicesConnected.Count)
                                    {
                                        CrossBleAdapter.Current.StopScan();
                                    }
                                }
                                device.WhenDisconnected().Subscribe(observer =>
                                {
                                    //notify interface
                                    //reconnect
                                    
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
    }
}
