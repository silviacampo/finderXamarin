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
using SkiaSharp.Views.Forms;
using SkiaSharp;

namespace testXamarin.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class ItemDetailOfflinePage : ContentPage
	{
		ItemDetailOfflineViewModel viewModel;

		public ItemDetailOfflinePage(ItemDetailOfflineViewModel viewModel)
		{
			InitializeComponent();

			MessagingCenter.Subscribe<object, string>(this, MessagingCenterService.Items.UpdateLocalGPS.ToString(), (s, e) =>
			{
				Device.BeginInvokeOnMainThread(() =>
				{
					//Todo: from e to $"({point.Latitude},{point.Longitude})";
					this.GPSLabel.Text = e;
					if (e == MessagingCenterService.Responses.FeatureNotSupported.ToString())
					{
						//Todo: show something
					}
					else
					{
						viewModel.device = JsonConvert.DeserializeObject<GPSPoint>(e);
					}
					//TODO
					if (viewModel.collar == null)
					{
						viewModel.collar = JsonConvert.DeserializeObject<GPSPoint>("{ \"Latitude\":45.51,\"Longitude\":-73.72,\"CreatedDate\":\"0001 - 01 - 01T00: 00:00\"}");
						this.CollarGPSLabel.Text = JsonConvert.SerializeObject(viewModel.collar);
					}
					else {
						viewModel.collar = new GPSPoint()
						{
							Longitude = viewModel.collar.Longitude + 0.01,
							Latitude = viewModel.collar.Latitude + 0.01
						};
						this.CollarGPSLabel.Text = JsonConvert.SerializeObject(viewModel.collar);
					}
					this.DistanceLabel.Text = $"{viewModel.CalculateCollarDistance()} km";

					this.CanvasBase.InvalidateSurface();
				});
			});

			MessagingCenter.Subscribe<object, string>(this, MessagingCenterService.Items.UpdateCollarGPS.ToString(), (s, e) =>
			{
				Device.BeginInvokeOnMainThread(() =>
				{
					this.CollarGPSLabel.Text = e;
					viewModel.collar = JsonConvert.DeserializeObject<GPSPoint>(e);
					this.CanvasBase.InvalidateSurface();
				});
			});

			MessagingCenter.Subscribe<object, string>(this, MessagingCenterService.Items.UpdateCompass.ToString(), (s, e) =>
			{
				Device.BeginInvokeOnMainThread(() =>
				{
					if (e == MessagingCenterService.Responses.FeatureNotSupported.ToString())
					{
						//Todo: show something
					}
					else
					{
						Averager a = new Averager(100, true);
						int angle = 360 - ((int)Math.Round(double.Parse(e), 0));
						this.CanvasBase.Rotation = a.DoAverage(angle);
						//if (angle != this.CanvasBase.Rotation)
						//	this.CollarGPSLabel.Text = this.CollarGPSLabel.Text + " (" + angle + "," + this.CanvasBase.Rotation + ")";
						//int angle = 360 - ((int)Math.Round(double.Parse(e),0));
						//if (((int)(this.CanvasBase.Rotation/15)) != (angle/15))
						//{
						//	this.CanvasBase.Rotation = angle;
						//}
					}
				});
			});

			if (!ScreenLock.IsActive)
				ScreenLock.RequestActive();
			else
				ScreenLock.RequestRelease();

			BindingContext = this.viewModel = viewModel;
		}

		public ItemDetailOfflinePage ()
		{
			InitializeComponent ();
		}

		protected override void OnAppearing()
		{
			base.OnAppearing();
			viewModel.StartServices();
		}

		protected override void OnDisappearing()
		{
			base.OnDisappearing();
			viewModel.StopServices();
		}

		//bool showFill = true;

		void OnCanvasViewTapped(object sender, EventArgs args)
		{
			//showFill ^= true;
			(sender as SKCanvasView).InvalidateSurface();
		}

		void OnCanvasViewPaintSurface(object sender, SKPaintSurfaceEventArgs args)
		{
			viewModel.CanvasPaintSurface(args);
		}
	}
	}