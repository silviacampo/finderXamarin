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
						device = JsonConvert.DeserializeObject<GPSPoint>(e);
					}
					//TODO
					if (collar == null)
					{
						collar = JsonConvert.DeserializeObject<GPSPoint>("{ \"Latitude\":45.51,\"Longitude\":-73.72,\"CreatedDate\":\"0001 - 01 - 01T00: 00:00\"}");
						this.CollarGPSLabel.Text = JsonConvert.SerializeObject(collar);
					}
					else {
						collar = new GPSPoint()
						{
							Longitude = collar.Longitude + 0.01,
							Latitude = collar.Latitude + 0.01
						};
						this.CollarGPSLabel.Text = JsonConvert.SerializeObject(collar);
					}
					this.DistanceLabel.Text = $"{gps.CalculateDistance(device, collar)} km";

					this.CanvasBase.InvalidateSurface();
				});
			});

			MessagingCenter.Subscribe<object, string>(this, MessagingCenterService.Items.UpdateCollarGPS.ToString(), (s, e) =>
			{
				Device.BeginInvokeOnMainThread(() =>
				{
					this.CollarGPSLabel.Text = e;
					collar = JsonConvert.DeserializeObject<GPSPoint>(e);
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
						if (angle != this.CanvasBase.Rotation)
							this.CollarGPSLabel.Text = this.CollarGPSLabel.Text + " (" + angle + "," + this.CanvasBase.Rotation + ")";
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

			compass = new CompassService();
			gps = new GPSService();

			BindingContext = this.viewModel = viewModel;
		}


		private GPSPoint CalculatePoint(GPSPoint device, GPSPoint collar, double scaleInMeters)
		{
			double latitude = collar.Latitude - device.Latitude;
			double longitude = collar.Longitude - device.Longitude;

			double verticaldistance = gps.CalculateDistance(device, new GPSPoint() { Latitude = collar.Latitude, Longitude = device.Longitude }) * 1000; //meters
			if (latitude < 0) {
				verticaldistance = -1 * verticaldistance;
			}
			double horizontaldistance = gps.CalculateDistance(device, new GPSPoint() { Latitude = device.Latitude, Longitude = collar.Longitude }) * 1000; //meters
			if (longitude < 0)
			{
				horizontaldistance = -1 * horizontaldistance;
			}

			return new GPSPoint()
				{
					Latitude = verticaldistance / scaleInMeters,
					Longitude = horizontaldistance / scaleInMeters,
					CreatedDate = DateTime.Now
				};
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
			//VibrationService.VibrateLong();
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
			//https://forums.xamarin.com/discussion/91436/how-to-achieve-advanced-performance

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

			float minsize = ((info.Height < info.Width)? info.Height: info.Width) - 6;
			//small circle
			canvas.DrawCircle(info.Width / 2, info.Height / 2, minsize / 4, paint);
			//big circle
			canvas.DrawCircle(info.Width /2, info.Height /2, minsize / 2, paint);
			//vertical line
			canvas.DrawLine(info.Width / 2, Math.Abs(info.Height - minsize) / 2, info.Width / 2, info.Height - Math.Abs(info.Height - minsize) / 2, paint);
			//horizontal line
			canvas.DrawLine(Math.Abs(info.Width- minsize)/2, info.Height / 2, info.Width - Math.Abs(info.Width - minsize) / 2, info.Height / 2, paint);
			//N
			string str = "N";
			canvas.DrawText(str, new SKPoint((info.Width / 2) + 10, 0 + 40), paintText);
			//device
			canvas.DrawCircle(info.Width / 2, info.Height / 2, 20, paintDevice);

			if (device != null && collar != null)
			{
				double distance = gps.CalculateDistance(device, collar) * 1000; //meters
				int scaleInMeters = CalculateScale(distance);
				//100 m
				string scalestr = scaleInMeters + " m";
				canvas.DrawText(scalestr, new SKPoint((info.Width *3 / 4) + 60, (info.Height * 1 / 4) - 60), paintText);
				//50 m
				string scaleministr = scaleInMeters/2 + " m";
				canvas.DrawText(scaleministr, new SKPoint((info.Width * 5 / 8) + 40, (info.Height * 3 / 8) - 40), paintText);
				//collar
				GPSPoint collarPoint = CalculatePoint(device, collar, scaleInMeters);
				// increase to the right
				float x = (info.Width / 2) + ((float)collarPoint.Longitude * minsize / 2); 
				// increase to the bottom
				float y = (info.Height / 2) - ((float)collarPoint.Latitude * minsize / 2);
				canvas.DrawCircle(x, y, 20, paintCollar);
			}


		}

		private int CalculateScale(double distance)
		{
			int distanceInt = (int)distance;
			if (distance < 1) {
				return 1;
			}
			else if (distance < 5)
			{
				return 5;
			}
			else if (distance < 10)
			{
				return 10;
			}
			else if (distance < 25)
			{
				return 25;
			}
			else if (distance < 50)
			{
				return 50;
			}
			else if (distance < 100)
			{
				return 100;
			}
			else if (distance < 200)
			{
				return 200;
			}
			else if (distance < 400)
			{
				return 400;
			}
			else if (distance < 600)
			{
				return 600;
			}
			else if (distance < 800)
			{
				return 800;
			}
			else if (distance < 1000)
			{
				return 1000;
			}
			else if (distance < 2000)
			{
				return 2000;
			}
			else if (distance < 4000)
			{
				return 4000;
			}
			else if (distance < 6000)
			{
				return 6000;
			}
			else if (distance < 8000)
			{
				return 8000;
			}
			else if (distance < 10000)
			{
				return 10000;
			}
			return 10000;
		}
	}

	class Averager
	{
		private double AverageFactor;
		private double PreviousAverage;
		private bool IsFirstCall = true;
		private bool IsAngle;
		private double HighLimit = 270;
		private double LowLimit = 90;

		/// <summary>
		/// Initializes Averager
		/// The averaged value will reach 66% in "AverageFactor" times 	the DoAverage is called
		 /// and 99% in 5 times the "Average factor"
		 /// Noise will be reduced "Average Factor" times
		 /// IsAngle = true suposses degrees from 0 to 360
		 /// </summary>
		 /// <param name="averageFactor"></param>
		 /// <param name="isAngle"></param>
		 public Averager(double averageFactor, bool isAngle)
		{
			if (averageFactor < 1)
			{
				throw new Exception("averageFactor should be >= to 1");
			}
			AverageFactor = averageFactor;
			IsAngle = isAngle;
		}

		public double DoAverage(double value)
		{
			if (IsFirstCall)    //Initialize accumulator
			{
				PreviousAverage = value;
				IsFirstCall = false;
				return value;
			}
			double localValue = value;
			if (IsAngle)        //Do the wrap around
			{
				if ((PreviousAverage > HighLimit) && (value < LowLimit))
				{
					localValue = value + 360;
				}
				else if ((value > HighLimit) && (PreviousAverage <
LowLimit))
				{
					localValue = value - 360;
				}
			}

			localValue = ((PreviousAverage * (AverageFactor - 1) +
localValue) / AverageFactor);

			if (IsAngle)
			{
				PreviousAverage = localValue % 360;
			}
			return PreviousAverage;
		}
	}
}