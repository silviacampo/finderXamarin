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
			PowerManager pm = (PowerManager)context.GetSystemService(Context.PowerService);
			PowerManager.WakeLock wakeLock = pm.NewWakeLock(WakeLockFlags.Partial, "BackgroundReceiver");
			wakeLock.Acquire();

			PeriodicService Service = new PeriodicService(context);
            context.StartService(new Intent(context, Service.Class));

			wakeLock.Release();
		}
	}
}