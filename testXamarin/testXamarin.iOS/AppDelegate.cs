using System;
using System.Collections.Generic;
using System.Linq;

using Foundation;
using UIKit;
using Xamarin.Forms;
using testXamarin.Services;
using testXamarin.Models;
using CoreBluetooth;
using CoreFoundation;

namespace testXamarin.iOS
{
    // The UIApplicationDelegate for the application. This class is responsible for launching the 
    // User Interface of the application, as well as listening (and optionally responding) to 
    // application events from iOS.
    [Register("AppDelegate")]
    public partial class AppDelegate : global::Xamarin.Forms.Platform.iOS.FormsApplicationDelegate
    {
        nint task;

        public override bool FinishedLaunching(UIApplication app, NSDictionary options)
        {
            global::Xamarin.Forms.Forms.Init();

            LoadApplication(new App());

            var notificationSettings = UIUserNotificationSettings.GetSettingsForTypes(
UIUserNotificationType.Alert | UIUserNotificationType.Badge | UIUserNotificationType.Sound, null
);
            app.RegisterUserNotificationSettings(notificationSettings);

            //toast
            UILocalNotification notification = new UILocalNotification();
            notification.AlertAction = "Alert";
            notification.AlertBody = "The app wake up and finish launching!";
            UIApplication.SharedApplication.ScheduleLocalNotification(notification);

            notification.ApplicationIconBadgeNumber = 1;

            UIApplication.SharedApplication.SetMinimumBackgroundFetchInterval(UIApplication.BackgroundFetchIntervalMinimum);

            task = UIApplication.BackgroundTaskInvalid;
            NSNotificationCenter.DefaultCenter.AddObserver(UIApplication.DidEnterBackgroundNotification, DoBackground);
            NSNotificationCenter.DefaultCenter.AddObserver(UIApplication.WillTerminateNotification, DoTerminate);

            BackGroundSync.Start();

            return base.FinishedLaunching(app, options);
        }

        private void DoBackground(NSNotification notification)
        {

            //var test = notification.InvokeOnMainThread();
            task = UIApplication.SharedApplication.BeginBackgroundTask(() => {
                DispatchQueue.MainQueue.DispatchAsync(() => {
                    //your code
                    BackGroundSync.Start();
                    NSTimer timer = NSTimer.CreateScheduledTimer(300, (_) => EndBackGroudTask());
                });
            });
        }

        private void DoTerminate(NSNotification noti)
        {
            UILocalNotification notification = new UILocalNotification();
            notification.AlertAction = "Alert";
            notification.AlertBody = "The app do terminate!";
            UIApplication.SharedApplication.ScheduleLocalNotification(notification);
            notification.ApplicationIconBadgeNumber = 1;
        }

        private void EndBackGroudTask()
        {
            if (task != UIApplication.BackgroundTaskInvalid)
            {
                UIApplication.SharedApplication.EndBackgroundTask(task);
                task = UIApplication.BackgroundTaskInvalid;
            }
        }

        public override void ReceivedLocalNotification(UIApplication application, UILocalNotification notification)
        {
            // show an alert
            UIAlertController okayAlertController = UIAlertController.Create(notification.AlertAction, notification.AlertBody, UIAlertControllerStyle.Alert);
            okayAlertController.AddAction(UIAlertAction.Create("OK", UIAlertActionStyle.Default, null));

            UIApplication.SharedApplication.KeyWindow.RootViewController.PresentViewController(okayAlertController, true, null);

            // reset our badge
            UIApplication.SharedApplication.ApplicationIconBadgeNumber = 0;
        }

        public override void PerformFetch(UIApplication application, Action<UIBackgroundFetchResult> completionHandler)
        {
            UILocalNotification notification = new UILocalNotification();
            notification.AlertAction = "Alert";
            notification.AlertBody = "The app performs fetch!";
            UIApplication.SharedApplication.ScheduleLocalNotification(notification);
            notification.ApplicationIconBadgeNumber = 1;

            BackGroundSync.Start();
            completionHandler(UIBackgroundFetchResult.NewData);
        }

        public override void WillTerminate(UIApplication uiApplication)
        {
            UILocalNotification notification = new UILocalNotification();
            notification.AlertAction = "Alert";
            notification.AlertBody = "The app will terminate!";
            UIApplication.SharedApplication.ScheduleLocalNotification(notification);
            notification.ApplicationIconBadgeNumber = 1;
            base.WillTerminate(uiApplication);
        }
    }
}

/*
 *             //https://stackoverflow.com/questions/11044095/ios-keep-an-app-running-like-a-service
            //https://developer.apple.com/documentation/usernotifications?language=objc
            //https://xamarinhelp.com/xamarin-background-tasks/
            //https://docs.microsoft.com/en-us/xamarin/ios/app-fundamentals/backgrounding/ios-backgrounding-techniques/ios-backgrounding-with-tasks
            //https://docs.microsoft.com/en-us/xamarin/ios/app-fundamentals/backgrounding/ios-backgrounding-techniques/registering-applications-to-run-in-background
            //https://forums.xamarin.com/discussion/33499/call-function-in-background-thread-indefinitely-for-every-x-minute-foreground-background
            //https://docs.microsoft.com/en-us/xamarin/ios/app-fundamentals/backgrounding/introduction-to-backgrounding-in-ios
 * 
 * //https://stackoverflow.com/questions/11044095/ios-keep-an-app-running-like-a-service
Create a private field to track our status:

UIBackgroundTaskIdentifier _bgTask;
Now call this method, to run your app like a service

if ([[UIDevice currentDevice] respondsToSelector:@selector(isMultitaskingSupported)]) 
{
   _bgTask = UIBackgroundTaskInvalid;
   [[NSNotificationCenter defaultCenter] addObserver:self
selector:@selector(doBackground:)
name:UIApplicationDidEnterBackgroundNotification object:nil];
}
Now create a selector-

- (void) doBackground:(NSNotification *)aNotification
{
   UIApplication *app = [UIApplication sharedApplication];

   if ([app respondsToSelector:@selector(beginBackgroundTaskWithExpirationHandler:)])
   {
      _bgTask = [app beginBackgroundTaskWithExpirationHandler:^
      {
         dispatch_async(dispatch_get_main_queue(), ^
         {
            if (_bgTask != UIBackgroundTaskInvalid)
            {
               [app endBackgroundTask:_bgTask];
               _bgTask = UIBackgroundTaskInvalid;
            }
         });
      }];
   }
}
When you finished your task, call below code-

UIApplication *app = [UIApplication sharedApplication];
if ([app respondsToSelector:@selector(endBackgroundTask:)]) 
{
   if (_bgTask != UIBackgroundTaskInvalid)
   {
      [app endBackgroundTask:_bgTask];
      _bgTask = UIBackgroundTaskInvalid;
   }
}
	 */
