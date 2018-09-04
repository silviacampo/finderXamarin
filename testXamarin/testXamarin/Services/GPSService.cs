using System;
using System.Threading.Tasks;
using testXamarin.Models;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace testXamarin.Services
{
	public class GPSService
    {
		public static async Task<GPSPoint> getLastLocation() {
			GPSPoint gps = SharedGPSPointDataStore.GetPoint();
			if (gps == null) {
				gps = await getLocationAsync();
				SharedGPSPointDataStore.StorePoint(gps);
			}
			return gps;
		}
		

		private static async Task<GPSPoint> getLocationAsync() {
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
				// Handle not supported on device exception
			}
			catch (PermissionException pEx)
			{
				// Handle permission exception
			}
			catch (Exception ex)
			{
				// Unable to get location
			}

			return point;

		}

		public static async Task<GPSPoint> getNewLocation()
		{
			GPSPoint gps =  await getLocationAsync();
			return gps;
		}

		public double CalculateDistance(GPSPoint point1, GPSPoint point2) {
			Location loc1 = new Location(point1.Latitude, point1.Longitude);
			Location loc2 = new Location(point2.Latitude, point2.Longitude);
			double km = Location.CalculateDistance(loc1, loc2, DistanceUnits.Kilometers);
			return km;
		}
		bool mustStop = false;
		public void Start()
		{
			Task.Run(() => notifyLastLocationAsync());
			Device.StartTimer(TimeSpan.FromSeconds(30), loop);
			bool loop()
			{
				Task.Run(() => notifyLastLocationAsync());
				return !mustStop;
			}
		}

		private async Task notifyLastLocationAsync()
		{
			GPSPoint point = await getLastLocation();
			Console.WriteLine($"GPS Point: ({point.Latitude},{point.Longitude})");
			MessagingCenter.Send<object, string>(this, "UpdateLocalGPS", $"{{\"Latitude\":{point.Latitude},\"Longitude\":{point.Longitude},\"CreatedDate\":\"0001 - 01 - 01T00: 00:00\"}}");
		}

		internal void Stop()
		{
			mustStop = true;
		}
	}
}
