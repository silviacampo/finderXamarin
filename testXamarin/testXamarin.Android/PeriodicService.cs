using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.Media;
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

			//https://docs.microsoft.com/en-us/xamarin/android/app-fundamentals/services/service-notifications
			// Work has finished, now dispatch anotification to let the user know.
			Notification.Builder notificationBuilder = new Notification.Builder(this)
				.SetSmallIcon(Resource.Drawable.ic_vol_type_speaker_dark)
				.SetDefaults(NotificationDefaults.Sound)
				.SetSound(RingtoneManager.GetDefaultUri(RingtoneType.Notification))
				.SetLargeIcon(Android.Graphics.BitmapFactory.DecodeResource(Resources, Resource.Drawable.ic_audiotrack_dark))
				.SetContentTitle("Finder") //Resources.GetString(Resource.String.notification_content_title))
				.SetContentText("Service running"); // Resources.GetString(Resource.String.notification_content_text));

			var notificationManager = (NotificationManager)GetSystemService(NotificationService);
			notificationManager.Notify(NOTIFICATION_ID, notificationBuilder.Build());

			UpdateNotification("update...");

			return StartCommandResult.NotSticky;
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