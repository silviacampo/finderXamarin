using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;

namespace testXamarin.Droid
{
	public class DeviceAndroid : IDevice
	{
		public string GetIdentifier()
		{
			return Settings.Secure.GetString(Forms.Context.ContentResolver, Settings.Secure.AndroidId);
		}
	}
}