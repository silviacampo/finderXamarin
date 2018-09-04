using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using testXamarin.Models;
using testXamarin.Services;
using testXamarin.ViewModels;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace testXamarin.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class ItemDetailPageOffline : ContentPage
	{
		ItemDetailViewModel viewModel;
		CompassService compass;
		GPSService gps;

		public ItemDetailPageOffline(ItemDetailViewModel viewModel)
		{
			InitializeComponent();

			MessagingCenter.Subscribe<object, string>(this, "UpdateLocalGPS", (s, e) =>
			{
				Device.BeginInvokeOnMainThread(() =>
				{
					//Todo: from e to $"({point.Latitude},{point.Longitude})";
					this.GPSLabel.Text = e;

				});
			});

			MessagingCenter.Subscribe<object, string>(this, "UpdateCollarGPS", (s, e) =>
			{
				Device.BeginInvokeOnMainThread(() =>
				{
					//Todo: from e to $"({point.Latitude},{point.Longitude})";
					this.CollarGPSLabel.Text = e;

				});
			});

			MessagingCenter.Subscribe<object, string>(this, "UpdateCompass", (s, e) =>
			{
				Device.BeginInvokeOnMainThread(() =>
				{
					//Todo: from e to $"({point.Latitude},{point.Longitude})";
					this.CompassLabel.Text = e;

				});
			});

			if (!ScreenLock.IsActive)
				ScreenLock.RequestActive();
			else
				ScreenLock.RequestRelease();

			compass = new CompassService();
			gps = new GPSService();
			//this.UpdateLocalPosition();

			BindingContext = this.viewModel = viewModel;
		}

		public ItemDetailPageOffline ()
		{
			InitializeComponent ();
		}

		protected override void OnAppearing()
		{
			base.OnAppearing();
			//your code here;
			compass.Start();
			VibrationService.VibrateLong();
			gps.Start();
		}

		protected override void OnDisappearing()
		{
			base.OnDisappearing();
			//your code here;
			compass.Stop();
			gps.Stop();
		}

		public void UpdateLocalPosition() {
			Device.StartTimer(TimeSpan.FromSeconds(30), loop); //30 sec
			bool loop()
			{
				Device.BeginInvokeOnMainThread(async() => {
					string test = "test";
					//GPSPoint point = await GPSService.getNewLocation();
					//string Text = $"({point.Latitude},{point.Longitude})";
					//MessagingCenter.Send<object, string>(this, "UpdateLocalGPS", Text);
					//more stuff;
				});
				return true;
			}

		}

		
	}
}