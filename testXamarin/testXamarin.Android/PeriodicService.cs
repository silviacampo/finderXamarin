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
using Xamarin.Forms;

namespace testXamarin.Droid
{
	[Service]
	public class PeriodicService : Service
	{
		public int counter = 0;

		public override IBinder OnBind(Intent intent)
		{
			return null;
		}

		public override StartCommandResult OnStartCommand(Intent intent, StartCommandFlags flags, int startId)
		{
			// From shared code or in your PCL
			MessagingCenter.Send<object, string>(this, "UpdateLabel", "Hello from Android");
			startTimer();
			return StartCommandResult.NotSticky;
		}

		public override void OnDestroy()
		{
			base.OnDestroy();
			Intent broadcastIntent = new Intent(this, typeof(BackgroundReceiver));
			SendBroadcast(broadcastIntent);
			stoptimertask();
		}

		private Timer timer;
		private TimerTask timerTask;
		long oldTime = 0;
		public void startTimer()
		{
			//set a new Timer
			timer = new Timer();

			//schedule the timer, to wake up every 1 second
			timer.Schedule(timerTask, 1000, 1000); //
		}

	public void stoptimertask()
	{
		//stop the timer, if it's not already null
		if (timer != null)
		{
			timer.Cancel();
			timer = null;
		}
	}

}
}