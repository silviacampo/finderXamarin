using System;
using System.Collections.Generic;
using System.Linq;

using Foundation;
using UIKit;
using Xamarin.Forms;
using testXamarin.Services;
using testXamarin.Models;
using CoreBluetooth;

namespace testXamarin.iOS
{
    // The UIApplicationDelegate for the application. This class is responsible for launching the 
    // User Interface of the application, as well as listening (and optionally responding) to 
    // application events from iOS.
    [Register("AppDelegate")]
    public partial class AppDelegate : global::Xamarin.Forms.Platform.iOS.FormsApplicationDelegate
	{
        //
        // This method is invoked when the application has loaded and is ready to run. In this 
        // method you should instantiate the window, load the UI into it and then make the window
        // visible.
        //
        // You have 17 seconds to return from this method, or iOS will terminate your application.
        //
        public override bool FinishedLaunching(UIApplication app, NSDictionary options)
        {
            global::Xamarin.Forms.Forms.Init();



			//CBCentralManager
			//https://developer.apple.com/library/archive/samplecode/HeartRateMonitor/Listings/HeartRateMonitor_HeartRateMonitorAppDelegate_m.html#//apple_ref/doc/uid/DTS40011322-HeartRateMonitor_HeartRateMonitorAppDelegate_m-DontLinkElementID_4

			ISharedLoginDataStore loginInfo = new SharedLoginDataStore();
			IDataStore<Base> baseDataStore = new SharedBaseDataStore();
			IDataStore<Collar> collarDataStore = new SharedCollarDataStore();
			IWebSocketService webSocket = new WebSocketService(loginInfo, baseDataStore, collarDataStore);
			webSocket.Start();
            webSocket.StartCheckingConnectivity();

            IBLEService bleService = new BLEService(baseDataStore, collarDataStore);
            bleService.Start();

            LoadApplication(new App());

			var notificationSettings = UIUserNotificationSettings.GetSettingsForTypes(
UIUserNotificationType.Alert | UIUserNotificationType.Badge | UIUserNotificationType.Sound, null
);
			app.RegisterUserNotificationSettings(notificationSettings);

			UILocalNotification notification = new UILocalNotification();
			NSDate.FromTimeIntervalSinceNow(15);
			//notification.AlertTitle = "Alert Title"; // required for Apple Watch notifications
			notification.AlertAction = "View Alert";
			notification.AlertBody = "Your 15 second alert has fired!";
			UIApplication.SharedApplication.ScheduleLocalNotification(notification);

			notification.ApplicationIconBadgeNumber = 1;

			// check for a local notification
			if (options.ContainsKey(UIApplication.LaunchOptionsLocalNotificationKey))
			{
				var localNotification = options[UIApplication.LaunchOptionsLocalNotificationKey] as UILocalNotification;
				if (localNotification != null)
				{
					UIAlertController okayAlertController = UIAlertController.Create(localNotification.AlertAction, localNotification.AlertBody, UIAlertControllerStyle.Alert);
					okayAlertController.AddAction(UIAlertAction.Create("OK", UIAlertActionStyle.Default, null));

					Window.RootViewController.PresentViewController(okayAlertController, true, null);

					// reset our badge
					UIApplication.SharedApplication.ApplicationIconBadgeNumber = 0;
				}
			}

			//https://xamarinhelp.com/xamarin-background-tasks/
			//https://docs.microsoft.com/en-us/xamarin/ios/app-fundamentals/backgrounding/ios-backgrounding-techniques/ios-backgrounding-with-tasks
			//https://docs.microsoft.com/en-us/xamarin/ios/app-fundamentals/backgrounding/ios-backgrounding-techniques/registering-applications-to-run-in-background
			//https://forums.xamarin.com/discussion/33499/call-function-in-background-thread-indefinitely-for-every-x-minute-foreground-background
			//https://docs.microsoft.com/en-us/xamarin/ios/app-fundamentals/backgrounding/introduction-to-backgrounding-in-ios

			UIApplication.SharedApplication.SetMinimumBackgroundFetchInterval(UIApplication.BackgroundFetchIntervalMinimum);
			nint taskID = UIApplication.SharedApplication.BeginBackgroundTask(() => {
				MessagingCenter.Send<object, string>(this, "UpdateLabel", "Hello from IOS2");
				// From shared code
				//backGroundTask.Start();

			});
			//UIApplication.SharedApplication.EndBackgroundTask(taskID);

			return base.FinishedLaunching(app, options);
        }

		public override void ReceivedLocalNotification(UIApplication application, UILocalNotification notification)
		{
			// show an alert
			UIAlertController okayAlertController = UIAlertController.Create(notification.AlertAction, notification.AlertBody, UIAlertControllerStyle.Alert);
			okayAlertController.AddAction(UIAlertAction.Create("OK", UIAlertActionStyle.Default, null));

			Window.RootViewController.PresentViewController(okayAlertController, true, null);

			// reset our badge
			UIApplication.SharedApplication.ApplicationIconBadgeNumber = 0;
		}

		public override void PerformFetch(UIApplication application, Action<UIBackgroundFetchResult> completionHandler)
		{
			// Check for new data, and display it
			//Toast.MakeText(context, "Received intent!", ToastLength.Short).Show();
			//PowerManager pm = (PowerManager)context.GetSystemService(Context.PowerService);
			//PowerManager.WakeLock wakeLock = pm.NewWakeLock((WakeLockFlags.Partial, "BackgroundReceiver");
			//wakeLock.Acquire();

			MessagingCenter.Send<object, string>(this, "UpdateLabel", "Hello from IOS");
			// From shared code
            Services.BackGroundSync backGroundTask = new Services.BackGroundSync();
			backGroundTask.Start();
			//wakeLock.Release();

			// Inform system of fetch results
			completionHandler(UIBackgroundFetchResult.NewData);
		}
}
}
