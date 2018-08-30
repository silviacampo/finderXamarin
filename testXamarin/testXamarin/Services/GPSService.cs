using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Essentials;

namespace testXamarin.Services
{
    public class GPSService
    {
		public static async System.Threading.Tasks.Task<Tuple<double, double>> getLocationAsync() {
			Tuple<double, double> point = new Tuple<double, double>(0,0);
			try
			{
				//var location = await Geolocation.GetLastKnownLocationAsync();

				var request = new GeolocationRequest(GeolocationAccuracy.Medium);
				Location location = await Geolocation.GetLocationAsync(request);

				if (location != null)
				{
					point = new Tuple<double, double>(location.Latitude, location.Longitude);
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
