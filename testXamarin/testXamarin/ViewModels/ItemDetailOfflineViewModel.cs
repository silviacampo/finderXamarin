using System;

using testXamarin.Models;
using testXamarin.Services;

namespace testXamarin.ViewModels
{
    public class ItemDetailOfflineViewModel : BaseViewModel
    {

		IGPSService _gpsService;
        public Collar Item { get; set; }
        public ItemDetailOfflineViewModel(IGPSService gpsService, Collar item = null)
        {
            Title = item?.Name;
            Item = item;
			_gpsService = gpsService;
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

		private GPSPoint CalculatePoint(GPSPoint device, GPSPoint collar, double scaleInMeters)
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
