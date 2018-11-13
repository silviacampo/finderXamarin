using System;
using CoreFoundation;
using Newtonsoft.Json;
using testXamarin.Models;
using testXamarin.Services;
using testXamarin.MacOS;
using Xamarin.Essentials;
using Xamarin.Forms;

[assembly: Dependency(typeof(MacOSGPSPointDataStore))]
namespace testXamarin.MacOS
{
	class MacOSGPSPointDataStore : IGPSPointDataStore
    {
		public void StorePoint(GPSPoint point)
		{
			string serialisedPoint = JsonConvert.SerializeObject(point);
			CFPreferences.SetAppValue(PreferencesService.Items.gpsPoint.ToString(), serialisedPoint);
		}

		public GPSPoint GetPoint()
		{
			return JsonConvert.DeserializeObject<GPSPoint>(CFPreferences.GetAppValue(PreferencesService.Items.gpsPoint.ToString()).ToString() ?? String.Empty);
		}
	}
}
