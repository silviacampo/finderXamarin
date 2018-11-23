
using Android.App;
using Android.Content.PM;
using Android.Runtime;
using Android.OS;
using Android.Content;
using Android;

namespace testXamarin.Droid
{
	[Activity(Label = "testXamarin", Icon = "@drawable/icon", Theme = "@style/MainTheme", MainLauncher = true, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation)]
    public class MainActivity : global::Xamarin.Forms.Platform.Android.FormsAppCompatActivity
    {
		private Intent ServiceIntent;
		private PeriodicService Service;

		protected override void OnCreate(Bundle bundle)
        {
            TabLayoutResource = Resource.Layout.Tabbar;
            ToolbarResource = Resource.Layout.Toolbar;

            base.OnCreate(bundle);

            global::Xamarin.Forms.Forms.Init(this, bundle);
			//https://developer.xamarin.com/releases/android/xamarin.android_7/xamarin.android_7.0/

			Xamarin.Essentials.Platform.Init(this, bundle);
			string path = ApplicationContext.GetExternalFilesDir(Environment.DirectoryDownloads).AbsolutePath;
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

			//var alarmIntent = new Intent(this, typeof(BackgroundReceiver));
			//var pending = PendingIntent.GetBroadcast(this, 0, alarmIntent, PendingIntentFlags.UpdateCurrent);

			//var alarmManager = GetSystemService(AlarmService).JavaCast<AlarmManager>();
			// alarmManager.SetRepeating(AlarmType.ElapsedRealtimeWakeup, SystemClock.ElapsedRealtime(), 300 * 1000, pending); // 5 mins

			//Service = new PeriodicService(this);
			//ServiceIntent = new Intent(this, Service.Class);
			//if (!IsMyServiceRunning(Service.Class))
			//{
			//StartService(ServiceIntent); // or StartForegroundService
			//}
			
			StartForegroundServiceComapt<PeriodicService>(this, null);
		}

		public void StartForegroundServiceComapt<T>(Context context, Bundle args = null) where T : Service
		{
			ServiceIntent = new Intent(context, typeof(T));
			if (args != null)
			{
				ServiceIntent.PutExtras(args);
			}
			ServiceIntent.SetAction(Constants.ACTION_START_SERVICE);
			if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
			{
				context.StartForegroundService(ServiceIntent);
			}
			else
			{
				context.StartService(ServiceIntent);
			}
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
		}

		public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
        {
            Xamarin.Essentials.Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);

            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
        }
    }
}

