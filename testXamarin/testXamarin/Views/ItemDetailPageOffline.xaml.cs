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
					int angle = ((int)Math.Round(double.Parse(e),0));
					if (((int)(this.CanvasBase.Rotation/10)) != (angle/10))
					{
						this.CanvasBase.Rotation = angle;
					}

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

		//bool showFill = true;

		void OnCanvasViewTapped(object sender, EventArgs args)
		{
			//showFill ^= true;
			(sender as SKCanvasView).InvalidateSurface();
		}

		void OnCanvasViewPaintSurface(object sender, SKPaintSurfaceEventArgs args)
		{
			SKImageInfo info = args.Info;
			SKSurface surface = args.Surface;
			SKCanvas canvas = surface.Canvas;

			canvas.Clear();

			SKPaint paint = new SKPaint
			{
				Style = SKPaintStyle.Stroke,
				Color = Color.Black.ToSKColor(),
				StrokeWidth = 10
			};

			SKPaint paintDevice = new SKPaint
			{
				Style = SKPaintStyle.Fill,
				Color = Color.Blue.ToSKColor(),
				StrokeWidth = 10
		};

			float minsize = ((info.Height < info.Width)? info.Height: info.Width) - 20;
			//small circle
			canvas.DrawCircle(info.Width / 2, info.Height / 2, minsize / 4, paint);
			//big circle
			canvas.DrawCircle(info.Width /2, info.Height /2, minsize / 2, paint);
			//device
			canvas.DrawCircle(info.Width / 2, info.Height / 2, 20, paintDevice);
			//vertical line
			canvas.DrawLine(info.Width / 2, 0, info.Width / 2, info.Height, paint);
			//N
			string str = "N";
			paint.TextSize = 10;
			canvas.DrawText(str, new SKPoint((info.Width / 2) + 5, 0), paint);
			//horizontal line
			canvas.DrawLine(0, info.Height /2, info.Width, info.Height/2, paint);

			/*
		    if (showFill)
			{
				paint.Style = SKPaintStyle.Fill;
				paint.Color = SKColors.Blue;
				canvas.DrawCircle(info.Width / 2, info.Height / 2, 100, paint);
			}
			*/
		}
	}
}