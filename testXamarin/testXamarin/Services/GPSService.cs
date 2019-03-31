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
		private int gpsSleep = GlobalService.GPSSleep;
		private static ILogger logger;
		IGPSPointDataStore _gpsPointDataStore;

        public GPSService(IGPSPointDataStore gPSPointDataStore) {
			_gpsPointDataStore = gPSPointDataStore;

            logger = DependencyService.Get<ILogManager>().GetLog();
        }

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
			GPSPoint gps = _gpsPointDataStore.GetPoint();
			if (gps == null)
			{
				gps = await GetLocationAsync();
				_gpsPointDataStore.StorePoint(gps);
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
			MessagingCenter.Send<IGPSService, GPSPoint>(this, MessagingCenterService.Items.UpdateLocalGPS.ToString(), point);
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
                    logger.Debug($"Latitude: {location.Latitude}, Longitude: {location.Longitude}, Time: {location.TimestampUtc}");
				}
			}
			catch (FeatureNotSupportedException fnsEx)
			{
				//MessagingCenter.Send<object, string>(this, MessagingCenterService.Items.UpdateLocalGPS.ToString(), MessagingCenterService.Responses.FeatureNotSupported.ToString());
				logger.Error("GPS Feature not supported: " + fnsEx.Message);

			}
			catch (PermissionException pEx)
			{
				//MessagingCenter.Send<object, string>(this, MessagingCenterService.Items.UpdateLocalGPS.ToString(), MessagingCenterService.Responses.PermissionMissing.ToString());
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
