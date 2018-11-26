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

		public const string domainURL = "https://test.whereisfinder.com";
		public const string aboutusURL = "https://test.whereisfinder.com/About";

		public const int backgroundInterval = 30; //30 secs

		public static List<string> EssentialsUnsupportedPlatforms = new List<string> { "WPF", Device.macOS };

		public static List<string> BleUnsupportedPlatforms = new List<string> { "WPF"};
        public static List<string> UBBSupportedPlatforms = new List<string> { "WPF", Device.UWP };
    }
}
