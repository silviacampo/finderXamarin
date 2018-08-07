using Android.Content;
using Android.OS;
using Android.Widget;
using Xamarin.Forms;

namespace testXamarin.Droid
{
[BroadcastReceiver]
	public class BackgroundReceiver : BroadcastReceiver
	{
		public override void OnReceive(Context context, Intent intent)
		{
			Toast.MakeText(context, "Received intent!", ToastLength.Short).Show();
			PowerManager pm = (PowerManager)context.GetSystemService(Context.PowerService);
			PowerManager.WakeLock wakeLock = pm.NewWakeLock(WakeLockFlags.Partial, "BackgroundReceiver");
			wakeLock.Acquire();

            // From shared code or in your PCL
            testXamarin.Services.BLE.Start();

			 MessagingCenter.Send<object, string>(this, "UpdateLabel", "Hello from Android");

			wakeLock.Release();
		}
	}
}