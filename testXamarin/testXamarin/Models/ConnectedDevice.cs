using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace testXamarin.Models
{
    public class ConnectedDevice
    {
		[JsonIgnore]
		public string DeviceId { get; set; }

		[JsonProperty(PropertyName = "t")]
		public string Type { get; set; }
		[JsonProperty(PropertyName = "p")]
		public string Platform { get; set; }
		[JsonProperty(PropertyName = "n")]
		public string Name { get; set; }
		[JsonProperty(PropertyName = "mo")]
		public string Model { get; set; }
		[JsonProperty(PropertyName = "ma")]
		public string Manufacturer { get; set; }
		[JsonProperty(PropertyName = "os")]
		public string OSVersion { get; set; }
	}

	/*
	 			// Device Model (SMG-950U, iPhone10,6)
			var device = DeviceInfo.Model;

			// Manufacturer (Samsung)
			var manufacturer = DeviceInfo.Manufacturer;

			// Device Name (Motz's iPhone)
			var deviceName = DeviceInfo.Name;

			// Operating System Version Number (7.0) //not in ios
			var version = DeviceInfo.VersionString;

			// Platform (Android)
			var platform = DeviceInfo.Platform;

			// Idiom (Phone)
			var idiom = DeviceInfo.Idiom;
			//add permission to access phone - I dont like it.
			//string id = DependencyService.Get<IDeviceInfoStore>().GetIdentifier();
	 
	 */
}
