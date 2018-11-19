using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace testXamarin.Services
{
    public class GlobalService
    {
		public const string mapURL = "https://test.whereisfinder.com/Pet/Map";
		public const string wssURL = "wss://test.whereisfinder.com/ws";

		public const string gpsFileURL = "https://www.w3.org/TR/PNG/iso_8859-1.txt"; // "https://test.whereisfinder.com/GPS/mgaoffline.ubx";
		public const string aboutusURL = "https://test.whereisfinder.com/aboutus";

		public const int backgroundInterval = 30; //30 secs

		public static List<string> EssentialsUnsupportedPlatforms = new List<string> { "WPF", Device.macOS };

		public static List<string> BleUnsupportedPlatforms = new List<string> { "WPF" };
	}
}
