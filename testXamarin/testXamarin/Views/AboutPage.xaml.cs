using System;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Plugin.BluetoothLE;
using Plugin.BluetoothLE.Server;
using testXamarin.Services;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace testXamarin.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class AboutPage : ContentPage
	{
		public AboutPage()
		{
            InitializeComponent();


// https://xamarinhelp.com/xamarin-background-tasks/
			// in xcode: First, enable Background Fetch. Go to Properties > iOS Application and Background Modes to enable Background Fetch.


            /*var saveButton = new Button { Text = "Save" };
			saveButton.Clicked += (sender, e) => {
				DependencyService.Get<ISaveAndLoad>().SaveText("temp.txt", input.Text);
			};
			var loadButton = new Button { Text = "Load" };
			loadButton.Clicked += (sender, e) => {
				output.Text = DependencyService.Get<ISaveAndLoad>().LoadText("temp.txt");
			};
			*/
            /*SERVER*/
            /*
			IGattServer server = CrossBleAdapter.Current.CreateGattServer();
			server.AddService(Guid.NewGuid(), true, InitService);


			server.Start(new AdvertisementData
			{
				LocalName = "TestServer"
			});
			*/
            /*CLIENT*/
            Preferences.Set("my_key", "my_value");
            var myValue = Preferences.Get("my_key", "default_value");
            Preferences.Remove("my_key");
            var myValue1 = Preferences.Get("my_key", "default_value");
            Preferences.Clear();
            // discover some devices
     /*
      if (CrossBleAdapter.Current != null)
			{
				var test = CrossBleAdapter.Current.Status;
				//CrossBleAdapter.Current.SetAdapterState(true);
				var test4 = CrossBleAdapter.Current.Status;
				var scan = CrossBleAdapter.Current.Scan();
				scan.Subscribe(scanResult =>
				{
                    try
                    {
                        // Once finding the device/scanresult you want
                        this.BLELabel.Text = scanResult.Device.Name + "found!";
                        if (scanResult.Device.Name == "Pepa")
                        {
                            var devicePepa = scanResult.Device;
                            devicePepa.Connect();

                            devicePepa.WhenAnyCharacteristicDiscovered().Subscribe(characteristic =>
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
                    catch (Exception e) {
                        var testerror = e.Message;
                    }

					
				});
				var test1 = CrossBleAdapter.Current.Status;
				var test3 = CrossBleAdapter.Current.IsScanning;
			}
		
            
            */
            /*
			CrossBleAdapter.Current.Scan().Subscribe(scanResult => {
				// Once finding the device/scanresult you want
				scanResult.Device.Connect();

				scanResult.Device.WhenAnyCharacteristicDiscovered().Subscribe(characteristic =>
				{
					// read, write, or subscribe to notifications here
					var result = characteristic.Read(); // use result.Data to see response
					byte[] bytes = new byte[] { 1,0,1};
					characteristic.Write(bytes);

					characteristic.EnableNotifications();
					characteristic.WhenNotificationReceived().Subscribe(newresult =>
					{
						//result.Data to get at response
					});
				});
			});
			*/
			

			
		}

		/*private async Task<byte[]> GetCharacteristic(Plugin.BluetoothLE.IGattCharacteristic characteristic) {
			var result = await characteristic.Read(); // use result.Data to see response
			return result.Data;
		}*/

		private void InitService(Plugin.BluetoothLE.Server.IGattService service)
		{
			var characteristic = service.AddCharacteristic
			(
				Guid.NewGuid(),
				CharacteristicProperties.Read | CharacteristicProperties.Write | CharacteristicProperties.WriteNoResponse,
				Plugin.BluetoothLE.Server.GattPermissions.Read | Plugin.BluetoothLE.Server.GattPermissions.Write
			);

			var notifyCharacteristic = service.AddCharacteristic
			(
				Guid.NewGuid(),
				CharacteristicProperties.Indicate | CharacteristicProperties.Notify,
				Plugin.BluetoothLE.Server.GattPermissions.Read | Plugin.BluetoothLE.Server.GattPermissions.Write
			);

			IDisposable notifyBroadcast = null;
			notifyCharacteristic.WhenDeviceSubscriptionChanged().Subscribe(e =>
			{
				var @event = e.IsSubscribed ? "Subscribed" : "Unsubcribed";

				if (notifyBroadcast == null)
				{
					notifyBroadcast = System.Reactive.Linq.Observable
						.Interval(TimeSpan.FromSeconds(1))
						.Where(x => notifyCharacteristic.SubscribedDevices.Count > 0)
						.Subscribe(_ =>
						{
							System.Diagnostics.Debug.WriteLine("Sending Broadcast");
							var dt = DateTime.Now.ToString("g");
							var bytes = System.Text.Encoding.UTF8.GetBytes(dt);
							notifyCharacteristic.Broadcast(bytes);
						});
				}
			});

			characteristic.WhenReadReceived().Subscribe(x =>
			{
				var write = "HELLO";

				// you must set a reply value
				x.Value = System.Text.Encoding.UTF8.GetBytes(write);

				x.Status = Plugin.BluetoothLE.Server.GattStatus.Success; // you can optionally set a status, but it defaults to Success
			});
			characteristic.WhenWriteReceived().Subscribe(x =>
			{
				var write = System.Text.Encoding.UTF8.GetString(x.Value, 0, x.Value.Length);
				// do something value
			});
		}
	}
}