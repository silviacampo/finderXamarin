using AppKit;
using Foundation;
using testXamarin.MacOS;
using testXamarin.Services;
using Xamarin.Forms;
//https://stackoverflow.com/questions/35279403/toast-equivalent-for-xamarin-forms

[assembly: Dependency(typeof(MacOSNotificationService))]
namespace testXamarin.MacOS
{
    class MacOSNotificationService : INotificationService
	{
		const double LONG_DELAY = 3.5;
		const double SHORT_DELAY = 2.0;

		NSTimer alertDelay;
		NSAlert alert;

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
            alert = new NSAlert()
            {
                AlertStyle = NSAlertStyle.Informational,
                InformativeText = message,
                MessageText = "Message from FindIt",
            };
            //alert.RunModal();
        }

		void DismissMessage()
		{
			if (alert != null)
			{
				alert.Dispose();
			}
			if (alertDelay != null)
			{
				alertDelay.Dispose();
			}
		}
	}
}