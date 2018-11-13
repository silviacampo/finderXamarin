using System;
using Newtonsoft.Json;
using testXamarin.Models;
using testXamarin.Services;
using testXamarin.WPF;
using Xamarin.Essentials;
using Xamarin.Forms;

[assembly: Dependency(typeof(WPFGPSPointDataStore))]
namespace testXamarin.WPF
{
	class WPFGPSPointDataStore : DataStore , IGPSPointDataStore
    {
		public void StorePoint(GPSPoint point)
		{
			string serialisedPoint = JsonConvert.SerializeObject(point);
			StoreAppSettings(PreferencesService.Items.gpsPoint.ToString(), serialisedPoint);
		}

		public GPSPoint GetPoint()
		{
			return JsonConvert.DeserializeObject<GPSPoint>(ReadAppSettings(PreferencesService.Items.gpsPoint.ToString()) ?? String.Empty);
		}
	}
}
