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
		GPSPoint device;
		GPSPoint collar;

		public ItemDetailPageOffline(ItemDetailViewModel viewModel)
		{
			InitializeComponent();

			MessagingCenter.Subscribe<object, string>(this, "UpdateLocalGPS", (s, e) =>
			{
				Device.BeginInvokeOnMainThread(() =>
				{
					//Todo: from e to $"({point.Latitude},{point.Longitude})";
					this.GPSLabel.Text = e;
					device = JsonConvert.DeserializeObject<GPSPoint>(e);
					//TODO
					if (collar == null)
					{
						collar = JsonConvert.DeserializeObject<GPSPoint>("{ \"Latitude\":45.1,\"Longitude\":-73.0,\"CreatedDate\":\"0001 - 01 - 01T00: 00:00\"}");
					}
					else {
						collar = new GPSPoint()
						{
							Longitude = collar.Longitude + 1,
							Latitude = collar.Latitude + 1
						};
					}
					this.DistanceLabel.Text = $"{gps.CalculateDistance(device, collar)} km";

					this.CanvasBase.InvalidateSurface();
				});
			});

			MessagingCenter.Subscribe<object, string>(this, "UpdateCollarGPS", (s, e) =>
			{
				Device.BeginInvokeOnMainThread(() =>
				{
					this.CollarGPSLabel.Text = e;
					collar = JsonConvert.DeserializeObject<GPSPoint>(e);
					this.CanvasBase.InvalidateSurface();
				});
			});

			MessagingCenter.Subscribe<object, string>(this, "UpdateCompass", (s, e) =>
			{
				Device.BeginInvokeOnMainThread(() =>
				{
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

		private GPSPoint CalculatePoint(GPSPoint device, GPSPoint collar)
		{
			if (device != null && collar != null)
			{
				double latitude = device.Latitude - collar.Latitude;
				double longitude = device.Longitude - collar.Longitude;
				return new GPSPoint()
				{
					Latitude = latitude,
					Longitude = longitude,
					CreatedDate = DateTime.Now
				};
			}
			else {
				return new GPSPoint();
			}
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

			SKPaint paintText = new SKPaint
			{
				Style = SKPaintStyle.StrokeAndFill,
				Color = Color.Black.ToSKColor(),
				StrokeWidth = 1,
				TextSize = 30
			
			};

			SKPaint paintDevice = new SKPaint
			{
				Style = SKPaintStyle.Fill,
				Color = Color.Blue.ToSKColor(),
				StrokeWidth = 10
		};

			SKPaint paintCollar = new SKPaint
			{
				Style = SKPaintStyle.Fill,
				Color = Color.Red.ToSKColor(),
				StrokeWidth = 10
			};

			float minsize = ((info.Height < info.Width)? info.Height: info.Width) - 10;
			//small circle
			canvas.DrawCircle(info.Width / 2, info.Height / 2, minsize / 4, paint);
			//big circle
			canvas.DrawCircle(info.Width /2, info.Height /2, minsize / 2, paint);
			//device
			canvas.DrawCircle(info.Width / 2, info.Height / 2, 20, paintDevice);
			if (device != null && collar != null)
			{
				double distance = gps.CalculateDistance(device, collar) * 1000; //meters
				int scaleInMeters = CalculateScale(distance);
				//collar
				GPSPoint collarPoint = CalculatePoint(device, collar);
				float x = info.Width / 2 + ((float)collarPoint.Longitude) * 10;
				float y = info.Height / 2 + ((float)collarPoint.Latitude) * 10;
				canvas.DrawCircle(x, y, 20, paintCollar);
			}

			//vertical line
			canvas.DrawLine(info.Width / 2, 0, info.Width / 2, info.Height, paint);
			//N
			string str = "N";
			canvas.DrawText(str, new SKPoint((info.Width / 2) + 10, 0 + 40), paintText);
			//horizontal line
			canvas.DrawLine(0, info.Height /2, info.Width, info.Height/2, paint);
		}

		private int CalculateScale(double distance)
		{
			return 100;
		}
	}
}