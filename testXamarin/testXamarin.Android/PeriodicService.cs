using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.Media;
using Android.OS;
using Android.Runtime;
using Android.Support.V4.App;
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

		public override bool OnUnbind(Intent intent)
		{
			return base.OnUnbind(intent);
		}

		public override StartCommandResult OnStartCommand(Intent intent, StartCommandFlags flags, int startId)
		{
            Toast.MakeText(this, "Received intent!", ToastLength.Short).Show();

            MessagingCenter.Send<object, string>(this, "UpdateLabel", "Hello from Android Service");

			//Forms.Init(this, null);

			//https://docs.microsoft.com/en-us/xamarin/android/app-fundamentals/services/foreground-services
			//https://github.com/xamarin/monodroid-samples/blob/master/ApplicationFundamentals/ServiceSamples/ForegroundServiceDemo/TimestampService.cs

			BackGroundSync backGroundTask = new BackGroundSync();
			backGroundTask.Start();

			//https://docs.microsoft.com/en-us/xamarin/android/app-fundamentals/services/service-notifications
			//https://developer.android.com/reference/android/app/Notification.Builder#setPriority(int)
			var notification = new Notification.Builder(this)
				.SetPriority(NotificationCompat.PriorityHigh)
				.SetOngoing(true)
				.SetSmallIcon(Resource.Drawable.ic_vol_type_speaker_dark)
				//.SetDefaults(NotificationDefaults.Sound)
				//.SetSound(RingtoneManager.GetDefaultUri(RingtoneType.Notification))
				.SetLargeIcon(Android.Graphics.BitmapFactory.DecodeResource(Resources, Resource.Drawable.ic_audiotrack_dark))
				.SetContentTitle("Finder") //Resources.GetString(Resource.String.notification_content_title))
				.SetContentText("Service running") // Resources.GetString(Resource.String.notification_content_text));
					//.AddAction(BuildRestartTimerAction())
		.AddAction(BuildStopServiceAction())
				.Build();
			//var notificationManager = (NotificationManager)GetSystemService(NotificationService);
			//notificationManager.Notify(NOTIFICATION_ID, notification.Build());

			//UpdateNotification("update...");
			StartForeground(NOTIFICATION_ID, notification);
			return StartCommandResult.NotSticky;
		}

		private Notification.Action BuildStopServiceAction()
		{
			var stopServiceIntent = new Intent(this, GetType());
			stopServiceIntent.SetAction(Constants.ACTION_STOP_SERVICE);
			var stopServicePendingIntent = PendingIntent.GetService(this, 0, stopServiceIntent, 0);

			var builder = new Notification.Action.Builder(Android.Resource.Drawable.IcMediaPause,
														  "Stop service",
														  stopServicePendingIntent);
			return builder.Build();

		}

		const int NOTIFICATION_ID = 13;

		void UpdateNotification(string content)
		{
			var notification = GetNotification(content);

			NotificationManager notificationManager = (NotificationManager)GetSystemService(Context.NotificationService);
			notificationManager.Notify(NOTIFICATION_ID, notification);
		}

		Notification GetNotification(string content)
		{
			// Set up an intent so that tapping the notifications returns to this app:
			Intent intent = new Intent(this, typeof(MainActivity));

			// Create a PendingIntent; we're only using one PendingIntent (ID = 0):
			const int pendingIntentId = 0;
			PendingIntent pendingIntent =
				PendingIntent.GetActivity(this, pendingIntentId, intent, PendingIntentFlags.OneShot);


			return new Notification.Builder(this)
					.SetContentTitle("Finder")
					.SetContentText(content)
					.SetSmallIcon(Resource.Drawable.ic_vol_type_speaker_dark)
					.SetLargeIcon(Android.Graphics.BitmapFactory.DecodeResource(Resources, Resource.Drawable.ic_audiotrack_dark))
					.SetContentIntent(pendingIntent).Build();
		}

		public override void OnDestroy()
		{
			base.OnDestroy();
			Intent broadcastIntent = new Intent(this, typeof(BackgroundReceiver));
			UpdateNotification("Service stopping");
			SendBroadcast(broadcastIntent);
		}
}
}