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

			MessagingCenter.Subscribe<IGPSService, GPSPoint>(this, MessagingCenterService.Items.UpdateLocalGPS.ToString(), (s, e) =>
			{
				Device.BeginInvokeOnMainThread(() =>
				{
					this.GPSLabel.Text = $"{{ \"Latitude\":{e.Latitude},\"Longitude\":{e.Longitude},\"CreatedDate\":\"{e.CreatedDate}\"}}";
					viewModel.device = e;
					this.DistanceLabel.Text = $"{viewModel.CalculateCollarDistance()} km";
					this.CanvasBase.InvalidateSurface();
				});
			});

			MessagingCenter.Subscribe<IBaseComService, GPSPoint>(this, MessagingCenterService.Items.UpdateCollarGPS.ToString(), (s, e) =>
			{
				Device.BeginInvokeOnMainThread(() =>
				{
					if (viewModel.Item.CollarNumber == e.CollarNumber)
					{
						this.CollarGPSLabel.Text = $"{{ \"Latitude\":{e.Latitude},\"Longitude\":{e.Longitude},\"CreatedDate\":\"{e.CreatedDate}\"}}";
						viewModel.collar = e;
						this.DistanceLabel.Text = $"{viewModel.CalculateCollarDistance()} km";
						this.CanvasBase.InvalidateSurface();
					}
				});
			});

			MessagingCenter.Subscribe<ICompassService, string>(this, MessagingCenterService.Items.UpdateCompass.ToString(), (s, e) =>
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