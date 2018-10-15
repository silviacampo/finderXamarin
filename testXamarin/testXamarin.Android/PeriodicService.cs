using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Java.Util;
using testXamarin.Services;
using Xamarin.Forms;

namespace testXamarin.Droid
{
	[Service]
	public class PeriodicService : Service
	{
        private Context mainActivity;

        public PeriodicService()
        {
        }

        public PeriodicService(Context mainActivity)
        {
            this.mainActivity = mainActivity;
        }

        public override IBinder OnBind(Intent intent)
		{
			return null;
		}

		public override StartCommandResult OnStartCommand(Intent intent, StartCommandFlags flags, int startId)
		{
			// From shared code or in your PCL

            Toast.MakeText(this, "Received intent!", ToastLength.Short).Show();
            //MessagingCenter.Send<object, string>(this, "UpdateLabel", "Hello from backgroundsync!");
            //PowerManager pm = (PowerManager)context.GetSystemService(Context.PowerService);
            //PowerManager.WakeLock wakeLock = pm.NewWakeLock(WakeLockFlags.Partial, "BackgroundReceiver");
            //wakeLock.Acquire();

            MessagingCenter.Send<object, string>(this, "UpdateLabel", "Hello from Android Service");
            // From shared code
            BackGroundSync backGroundTask = new BackGroundSync();
            //backGroundTask.Start();
            //wakeLock.Release();

            return StartCommandResult.NotSticky;
		}

		public override void OnDestroy()
		{
			base.OnDestroy();
			Intent broadcastIntent = new Intent(this, typeof(BackgroundReceiver));
			SendBroadcast(broadcastIntent);
		}
}
}