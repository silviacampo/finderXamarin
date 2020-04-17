using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using testXamarin.Models;
using Xamarin.Forms;

namespace testXamarin.Services
{
    public class GlobalService
    {
		#region URL
		public const string wssURL = "wss://test.whereisfinder.com/ws";
		public const string domainURL = "https://test.whereisfinder.com";
		public const string aboutusURL = domainURL + "/About";
		///Identity/Account/SilentLogin?Username=SilviaCampo&ReturnUrl=%2FPet%2FMap%3Fusername%3DSilviaCampo%26collarnumber%3D1
		public const string mapURL = domainURL + "/Pet/Map2";
		public const string missingSubscriptionURL = domainURL + "/user/fixmissingsubscription";
		#endregion

		public const int backgroundInterval = 30; //30 secs
		public const int WebSocketWaitRetry = 30; //30 secs

		#region SupportedCultures
		public const string EnCulture = "en";
		public const string FrCulture = "fr";
		public const string EsCulture = "es";
		public const string DefaultCulture = EnCulture;
        public static readonly List<Language> Languages = new List<Language> { new Language { Name = GlobalService.EnCulture, DisplayName = AppResources.EnglishOpt}, new Language { Name = GlobalService.FrCulture, DisplayName = AppResources.FrenchOpt}, new Language { Name = GlobalService.EsCulture, DisplayName = AppResources.SpanishOpt } };
        public static readonly Language  DefaultLanguage = new Language { Name = GlobalService.EnCulture, DisplayName = AppResources.EnglishOpt};
    #endregion

    #region SupportedPlatforms
    public static List<string> EssentialsUnsupportedPlatforms = new List<string> { Device.WPF, Device.macOS };
		public static List<string> BleUnsupportedPlatforms = new List<string> { Device.WPF, Device.macOS };
        public static List<string> WebviewJSUnsupportedPlatforms = new List<string> { Device.WPF };
		public static List<string> UBBSupportedPlatforms = new List<string> { Device.WPF, Device.UWP, Device.macOS };
        public static List<string> EssentialsVibrationUnsupportedPlatforms = new List<string> { Device.UWP };
		public static List<string> CurrentCultureNotFromCurrentThreadPlatforms = new List<string> { Device.Android, Device.iOS };
		#endregion

		#region Base Communication (BLE, USB)
		public const int BaseComTimeoutTimerResolution = 10;       //time of 1 tick in seconds
		public const int BaseComConnectionTimeOut = 600;
		public const int BaseComMessageTimeOut = 60;
		public const int BaseComMessageMaxAttempts = 3;

		public const string ReceivingCharacteristicName = "0000ffe2-0000-1000-8000-00805f9b34fb";
		public const string SendingCharacteristicName = "0000ffe1-0000-1000-8000-00805f9b34fb";

		public const int BleActive = 60;
		public const int BleSleep = 300;

		public const int USBWait = 60;
		#endregion

		#region GPS
		public const int GPSSleep = 30;
		#endregion

		#region Notification
		public const double Toast_Long_Delay = 3.5;
		public const double Toast_Short_Delay = 2;

		public const double Vibration_Long_Delay = 1;
		public const double Vibration_Short_Delay = 0.5;
		#endregion

		#region DownloadFileService
		public const string GPSFilename = "mgaoffline";
		public const string GPSExtension = "ubx";

		public const string CollarLoraUpdateFilename = "testfile";
		public const string CollarLoraUpdateExtension = "txt";

		public const string CollarGPSUpdateFilename = "testfile";
		public const string CollarGPSUpdateExtension = "txt";

		public const string CollarConfigFilename = "testfile";
		public const string CollarConfigExtension = "txt";

		public const string BaseLoraUpdateFilename = "testfile";
		public const string BaseLoraUpdateExtension = "txt";

		public const string BaseBLEUpdateFilename = "testfile";
		public const string BaseBLEUpdateExtension = "txt";

		public const string BaseConfigFilename = "testfile";
		public const string BaseConfigExtension = "txt";
		#endregion
	}
}
