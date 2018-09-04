using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using Newtonsoft.Json;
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
					GPSPoint device = JsonConvert.DeserializeObject<GPSPoint>(e);
					GPSPoint collar = JsonConvert.DeserializeObject<GPSPoint>("{ \"Latitude\":45.1,\"Longitude\":-73.0,\"CreatedDate\":\"0001 - 01 - 01T00: 00:00\"}");//(this.CollarGPSLabel.Text);
					this.DistanceLabel.Text = $"{gps.CalculateDistance(device, collar)} km";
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
	}
}