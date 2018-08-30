using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using testXamarin.Models;
using Xamarin.Essentials;

namespace testXamarin.Services
{
    class SharedGPSPointDataStore
    {
		public static void StorePoint(GPSPoint point)
		{
			string serialisedPoint = JsonConvert.SerializeObject(point);
			Preferences.Remove(PreferencesService.Items.gpsPoint.ToString());
			Preferences.Set(PreferencesService.Items.gpsPoint.ToString(), serialisedPoint);
		}


		public static GPSPoint GetPoint()
		{
			return JsonConvert.DeserializeObject<GPSPoint>(Preferences.Get(PreferencesService.Items.gpsPoint.ToString(), String.Empty));
		}
	}
}
