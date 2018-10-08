using Android.Content;
using Android.OS;
using Android.Widget;
using Xamarin.Forms;

namespace testXamarin.Droid
{
[BroadcastReceiver]
	public class BackgroundReceiver : BroadcastReceiver
	{
		static testXamarin.Services.BackGroundSync backGroundTask;

		static BackgroundReceiver() {
			backGroundTask = new testXamarin.Services.BackGroundSync();
		}

		public override void OnReceive(Context context, Intent intent)
		{
			//Toast.MakeText(context, "Received intent!", ToastLength.Short).Show();
			//PowerManager pm = (PowerManager)context.GetSystemService(Context.PowerService);
			//PowerManager.WakeLock wakeLock = pm.NewWakeLock(WakeLockFlags.Partial, "BackgroundReceiver");
			//wakeLock.Acquire();

			MessagingCenter.Send<object, string>(this, "UpdateLabel", "Hello from Android");
			// From shared code
			backGroundTask.Start();



			//wakeLock.Release();
		}
	}
}