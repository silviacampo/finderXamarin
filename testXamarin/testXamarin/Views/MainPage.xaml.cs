using System;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace testXamarin.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class MainPage : TabbedPage
	{
		public MainPage ()
		{
			InitializeComponent ();

			MessagingCenter.Subscribe<object, string>(this, "UpdateLabel", (s, e) =>
			{
				Device.BeginInvokeOnMainThread(() =>
				{
					//BackgroundServiceLabel.Text = e;
					// <Label Text="Welcome to Xamarin Forms!" x: Name = "BackgroundServiceLabel"   VerticalOptions = "Center" HorizontalOptions = "Center" />
				});
			});
		}
	}
}