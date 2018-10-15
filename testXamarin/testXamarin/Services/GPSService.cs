using System;
using System.Threading.Tasks;
using Newtonsoft.Json;
using testXamarin.Models;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace testXamarin.Services
{
	public class GPSService: IGPSService
    {
		private bool mustStop = false;
		private int gpsSleep = 30;
		private static ILogger logger = DependencyService.Get<ILogManager>().GetLog();

		public void Start()
		{
			Task.Run(() => NotifyNewLocationAsync());
			Device.StartTimer(TimeSpan.FromSeconds(gpsSleep), loop);
			bool loop()
			{
				Task.Run(() => NotifyNewLocationAsync());
				return !mustStop;
			}
		}

		public void Stop()
		{
			mustStop = true;
		}

		public async Task<GPSPoint> GetLastLocation()
		{
			GPSPoint gps = SharedGPSPointDataStore.GetPoint();
			if (gps == null)
			{
				gps = await GetLocationAsync();
				SharedGPSPointDataStore.StorePoint(gps);
			}
			return gps;
		}

		public double CalculateDistance(GPSPoint point1, GPSPoint point2)
		{
			Location loc1 = new Location(point1.Latitude, point1.Longitude);
			Location loc2 = new Location(point2.Latitude, point2.Longitude);
			double km = Location.CalculateDistance(loc1, loc2, DistanceUnits.Kilometers);
			return km;
		}

		private async Task NotifyNewLocationAsync()
		{
			GPSPoint point = await GetNewLocation();
			point.CreatedDate = DateTime.Now;
			logger.Debug($"GPS Point: ({point.Latitude},{point.Longitude})");
			MessagingCenter.Send<object, string>(this, MessagingCenterService.Items.UpdateLocalGPS.ToString(), JsonConvert.SerializeObject(point));
		}

		private async Task<GPSPoint> GetLocationAsync()
		{
			GPSPoint point = new GPSPoint();
			try
			{
				//var location = await Geolocation.GetLastKnownLocationAsync();

				var request = new GeolocationRequest(GeolocationAccuracy.Best);
				Location location = await Geolocation.GetLocationAsync(request);

				if (location != null)
				{
					point = new GPSPoint() { Latitude = location.Latitude, Longitude = location.Longitude, CreatedDate = location.TimestampUtc.DateTime };
					Console.WriteLine($"Latitude: {location.Latitude}, Longitude: {location.Longitude}, Time: {location.TimestampUtc}");
				}
			}
			catch (FeatureNotSupportedException fnsEx)
			{
				MessagingCenter.Send<object, string>(this, MessagingCenterService.Items.UpdateLocalGPS.ToString(), MessagingCenterService.Responses.FeatureNotSupported.ToString());
				logger.Error("GPS Feature not supported: " + fnsEx.Message);

			}
			catch (PermissionException pEx)
			{
				MessagingCenter.Send<object, string>(this, MessagingCenterService.Items.UpdateLocalGPS.ToString(), MessagingCenterService.Responses.PermissionMissing.ToString());
				logger.Error("Permissing missing: " + pEx.Message);
			}
			catch (Exception ex)
			{
				logger.Error("Compass Error: " + ex.Message);
			}

			return point;

		}

		private async Task<GPSPoint> GetNewLocation()
		{
			GPSPoint gps = await GetLocationAsync();
			return gps;
		}
	}
}
