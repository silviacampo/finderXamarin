//https://forums.xamarin.com/discussion/54272/how-to-get-the-imei-number
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Telephony;
using Android.Views;
using Android.Widget;
using testXamarin.Droid;
using testXamarin.Services;
using Xamarin.Forms;
using static Android.Media.Audiofx.EnvironmentalReverb;

[assembly: Xamarin.Forms.Dependency(typeof(AndroidDeviceInfoStore))]
namespace testXamarin.Droid
{
	class AndroidDeviceInfoStore : IDeviceInfoStore
	{
		public string GetIdentifier()
		{
			var telephonyManager = (TelephonyManager)Forms.Context.GetSystemService(Android.Content.Context.TelephonyService);
			var IMEI = telephonyManager.DeviceId; // Example: “356457091758419” = This is the correct IMEI
			return IMEI;
		}
	}
}