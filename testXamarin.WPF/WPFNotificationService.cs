using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using testXamarin.Services;
using testXamarin.WPF;
using Xamarin.Forms;

[assembly: Dependency(typeof(WPfNotificationService))]
namespace testXamarin.WPF
{
	class WPfNotificationService : INotificationService
	{
		private const double LONG_DELAY = 3.5;
		private const double SHORT_DELAY = 2.0;

		public void ShowLongToast(string message)
		{
			ShowMessage(message, LONG_DELAY);
		}

		public void ShowToast(string message)
		{
			ShowMessage(message, SHORT_DELAY);
		}

		private void ShowMessage(string message, double duration)
		{
			var label = new TextBlock
			{
				Text = message,
				Foreground = new SolidColorBrush(Colors.White),
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center,
			};
			//var style = new System.Windows.Style { TargetType = typeof((FlyoutPresenter) };
			//style.Setters.Add(new Setter(Control.BackgroundProperty, new SolidColorBrush(Colors.Black)));
			//style.Setters.Add(new Setter(FrameworkElement.MaxHeightProperty, 1));
			//var flyout = new Flyout
			//{
			//	Content = label,
			//	Placement = FlyoutPlacementMode.Full,
			//	FlyoutPresenterStyle = style,
			//};

			//flyout.ShowAt(Window.Current.Content as FrameworkElement);

			var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(duration) };
			timer.Tick += (sender, e) => {
				timer.Stop();
				//flyout.Hide();
			};
			timer.Start();
		}
	}
}
