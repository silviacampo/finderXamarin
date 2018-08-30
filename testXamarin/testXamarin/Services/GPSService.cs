using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using testXamarin.Models;
using Xamarin.Essentials;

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

				var request = new GeolocationRequest(GeolocationAccuracy.Medium);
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
    }
}
