using System;
using System.Collections.Generic;
using System.Text;

namespace testXamarin.Models
{
    public class ConnectedDevice
    {
		public string DeviceId { get; set; }
		public string Type { get; set; }
		public string Platform { get; set; }
		public string Name { get; set; }
		public string Model { get; set; }
		public string Manufacturer { get; set; }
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
