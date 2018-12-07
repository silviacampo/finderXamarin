using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using testXamarin.Services;
using testXamarin.WPF;
using WPFNotification.Core.Configuration;
using WPFNotification.Model;
using WPFNotification.Services;
using Xamarin.Forms;

[assembly: Dependency(typeof(WPfNotificationService))]
namespace testXamarin.WPF
{
	class WPfNotificationService : INotificationService
	{
		public void ShowLongToast(string message)
		{
			ShowMessage(message, GlobalService.Toast_Long_Delay);
		}

		public void ShowToast(string message)
		{
			ShowMessage(message, GlobalService.Toast_Short_Delay);
		}

		private void ShowMessage(string message, double duration)
		{
			var newNotification = new Notification()
			{
				Title = "Message from Finder",
				Message = message
			};

			NotificationDialogService notService = new NotificationDialogService();
			NotificationConfiguration config = new NotificationConfiguration(TimeSpan.FromSeconds(duration), 300, 150, string.Empty, NotificationFlowDirection.RightBottom) ;
			notService.ShowNotificationWindow(newNotification, config);

			var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(duration) };
			timer.Tick += (sender, e) => {
				timer.Stop();
				notService.ClearNotifications();
			};
			timer.Start();
		}
	}
}
