using System;
using SkiaSharp;
using SkiaSharp.Views.Forms;
using testXamarin.Models;
using testXamarin.Services;
using Xamarin.Forms;

namespace testXamarin.ViewModels
{
    public class ItemDetailOfflineViewModel : BaseViewModel
    {
        public Collar Item { get; set; }
		public GPSPoint device;
		public GPSPoint collar;

		IGPSService _gpsService;
		ICompassService _compassService;
		ILogManager _logManager;

		public ItemDetailOfflineViewModel(IGPSService gpsService, ICompassService compassService, ILogManager logManager, Collar item = null)
        {
			Title = item?.Name;
            Item = item;
			_gpsService = gpsService;
			_compassService = compassService;
			_logManager = logManager;
        }

		public void StartServices()
		{
			_compassService.Start();
			_gpsService.Start();
		}

		public void StopServices()
		{
			_compassService.Stop();
			_gpsService.Stop();
		}

		public void CanvasPaintSurface(SKPaintSurfaceEventArgs args)
		{
			//https://forums.xamarin.com/discussion/91436/how-to-achieve-advanced-performance

			SKImageInfo info = args.Info;
			SKSurface surface = args.Surface;
			SKCanvas canvas = surface.Canvas;

			canvas.Clear();

			float minsize = ((info.Height < info.Width) ? info.Height : info.Width) - 6;

			using (SKPaint paint = new SKPaint
			{
				Style = SKPaintStyle.Stroke,
				Color = Color.Black.ToSKColor(),
				StrokeWidth = 10
			}) {
				//small circle
				canvas.DrawCircle(info.Width / 2, info.Height / 2, minsize / 4, paint);
				//big circle
				canvas.DrawCircle(info.Width / 2, info.Height / 2, minsize / 2, paint);
				//vertical line
				canvas.DrawLine(info.Width / 2, (info.Height - minsize) / 2, info.Width / 2, info.Height - (info.Height - minsize) / 2, paint);
				//horizontal line
				canvas.DrawLine((info.Width - minsize) / 2, info.Height / 2, info.Width - (info.Width - minsize) / 2, info.Height / 2, paint);
			}
			//device
			using (SKPaint paintDevice = new SKPaint
			{
				Style = SKPaintStyle.Fill,
				Color = Color.Blue.ToSKColor(),
				StrokeWidth = 10
			}) {
				canvas.DrawCircle(info.Width / 2, info.Height / 2, 20, paintDevice);
			}

			using (SKPaint paintText = new SKPaint
			{
				Style = SKPaintStyle.StrokeAndFill,
				Color = Color.Black.ToSKColor(),
				StrokeWidth = 1,
				TextSize = 30

			}) {
				//N
				string str = "N";
				canvas.DrawText(str, new SKPoint((info.Width / 2) + 10, 0 + 40), paintText);

				if (device != null && collar != null)
				{
					double distance = _gpsService.CalculateDistance(device, collar) * 1000; //meters
					int scaleInMeters = CalculateScale(distance);
					//100 m
					string scalestr = scaleInMeters + " m";
					canvas.DrawText(scalestr, new SKPoint((info.Width * 3 / 4) + 60, (info.Height * 1 / 4) - 60), paintText);
					//50 m
					string scaleministr = scaleInMeters / 2 + " m";
					canvas.DrawText(scaleministr, new SKPoint((info.Width * 5 / 8) + 40, (info.Height * 3 / 8) - 40), paintText);
					//collar
					GPSPoint collarPoint = CalculateCollarPoint(device, collar, scaleInMeters);
					// increase to the right
					float x = (info.Width / 2) + ((float)collarPoint.Longitude * minsize / 2);
					// increase to the bottom
					float y = (info.Height / 2) - ((float)collarPoint.Latitude * minsize / 2);

					using (SKPaint paintCollar = new SKPaint
					{
						Style = SKPaintStyle.Fill,
						Color = Color.Red.ToSKColor(),
						StrokeWidth = 10
					}) {
						canvas.DrawCircle(x, y, 20, paintCollar);
					}
				}
			}
		}

		public double CalculateCollarDistance()
		{
			if (device != null && collar != null)
			{
				return _gpsService.CalculateDistance(device, collar);
			}
			else return 0;
		}

		private int CalculateScale(double distance)
		{
			int distanceInt = (int)distance;
			if (distance < 1)
			{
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

		private GPSPoint CalculateCollarPoint(GPSPoint device, GPSPoint collar, double scaleInMeters)
		{
			double latitude = collar.Latitude - device.Latitude;
			double longitude = collar.Longitude - device.Longitude;

			double verticaldistance = _gpsService.CalculateDistance(device, new GPSPoint() { Latitude = collar.Latitude, Longitude = device.Longitude }) * 1000; //meters
			if (latitude < 0)
			{
				verticaldistance = -1 * verticaldistance;
			}
			double horizontaldistance = _gpsService.CalculateDistance(device, new GPSPoint() { Latitude = device.Latitude, Longitude = collar.Longitude }) * 1000; //meters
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
	}
}
