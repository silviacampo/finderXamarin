
using Android.App;
using Android.Content.PM;
using Android.Runtime;
using Android.OS;
using Android.Content;
using Android;
using testXamarin.Services;
using testXamarin.Models;

namespace testXamarin.Droid
{
	[Activity(Label = "testXamarin", Icon = "@drawable/icon", Theme = "@style/MainTheme", MainLauncher = true, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation)]
    public class MainActivity : global::Xamarin.Forms.Platform.Android.FormsAppCompatActivity
    {
        protected override void OnCreate(Bundle bundle)
        {
            TabLayoutResource = Resource.Layout.Tabbar;
            ToolbarResource = Resource.Layout.Toolbar;

            base.OnCreate(bundle);

            global::Xamarin.Forms.Forms.Init(this, bundle);
			//https://developer.xamarin.com/releases/android/xamarin.android_7/xamarin.android_7.0/

			Xamarin.Essentials.Platform.Init(this, bundle);
			ISharedLoginDataStore loginInfo = new SharedLoginDataStore();
			IDataStore<Base> baseDataStore = new SharedBaseDataStore();
			IDataStore<Collar> collarDataStore = new SharedCollarDataStore();
			IWebSocketService webSocket = new WebSocketService(loginInfo, baseDataStore, collarDataStore);
			webSocket.Start();
			webSocket.StartCheckingConnectivity();

			IBLEService bleService = new BLEService(baseDataStore, collarDataStore);
			bleService.Start();

			LoadApplication(new App());

            this.RequestPermissions(new[]
           {
                Manifest.Permission.AccessCoarseLocation,
                Manifest.Permission.BluetoothPrivileged,
                Manifest.Permission.WakeLock,
				Manifest.Permission.Internet,
				Manifest.Permission.AccessNetworkState,
				Manifest.Permission.Vibrate
			}, 0);

            var alarmIntent = new Intent(this, typeof(BackgroundReceiver));
			var pending = PendingIntent.GetBroadcast(this, 0, alarmIntent, PendingIntentFlags.UpdateCurrent);
            
            var alarmManager = GetSystemService(AlarmService).JavaCast<AlarmManager>();
            alarmManager.SetRepeating(AlarmType.ElapsedRealtimeWakeup, SystemClock.ElapsedRealtime(), 3000 * 100, pending); // + 3 * 100
		}

        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
        {
            Xamarin.Essentials.Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);

            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
        }
    }
}

