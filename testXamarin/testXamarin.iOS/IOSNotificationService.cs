using System;
using Foundation;
using testXamarin.iOS;
using testXamarin.Services;
using UIKit;
using Xamarin.Forms;
//https://stackoverflow.com/questions/35279403/toast-equivalent-for-xamarin-forms

[assembly: Dependency(typeof(IOSNotificationService))]
namespace testXamarin.iOS
{
	class IOSNotificationService : INotificationService
	{
		const double LONG_DELAY = 3.5;
		const double SHORT_DELAY = 2.0;

		NSTimer alertDelay;
		UIAlertController alert;

		public void ShowLongToast(string message)
		{
			ShowAlert(message, LONG_DELAY);
		}

		public void ShowToast(string message)
		{
			ShowAlert(message, SHORT_DELAY);
		}

		void ShowAlert(string message, double seconds)
		{
			alertDelay = NSTimer.CreateScheduledTimer(seconds, (obj) =>
			{
				DismissMessage();
			});
			alert = UIAlertController.Create(null, message, UIAlertControllerStyle.Alert);
			UIApplication.SharedApplication.KeyWindow.RootViewController.PresentViewController(alert, true, null);
		}

		void DismissMessage()
		{
			if (alert != null)
			{
				alert.DismissViewController(true, null);
			}
			if (alertDelay != null)
			{
				alertDelay.Dispose();
			}
		}
	}
}