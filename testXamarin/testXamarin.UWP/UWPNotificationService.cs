using System;
using testXamarin.Services;
using testXamarin.UWP;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Media;
using Xamarin.Forms;

[assembly: Dependency(typeof(UWPNotificationService))]
namespace testXamarin.UWP
{
	class UWPNotificationService : INotificationService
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
				Foreground = new SolidColorBrush(Windows.UI.Colors.White),
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center,
			};
			var style = new Windows.UI.Xaml.Style { TargetType = typeof(FlyoutPresenter) };
			style.Setters.Add(new Windows.UI.Xaml.Setter(Control.BackgroundProperty, new SolidColorBrush(Windows.UI.Colors.Black)));
			style.Setters.Add(new Windows.UI.Xaml.Setter(FrameworkElement.MaxHeightProperty, 1));
			var flyout = new Flyout
			{
				Content = label,
				Placement = FlyoutPlacementMode.Full,
				FlyoutPresenterStyle = style,
			};

			flyout.ShowAt(Window.Current.Content as FrameworkElement);

			var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(duration) };
			timer.Tick += (sender, e) => {
				timer.Stop();
				flyout.Hide();
			};
			timer.Start();
		}
	}
}
