using System;
using CoreFoundation;
using testXamarin.MacOS;
using testXamarin.Services;
using Xamarin.Forms;

[assembly: Dependency(typeof(MacOSDeviceInfoDataStore))]
namespace testXamarin.MacOS
{
	public class MacOSDeviceInfoDataStore : IDeviceInfoDataStore
	{
		public void StoreId(string guid)
		{
			CFPreferences.RemoveAppValue(PreferencesService.Items.hardwareGuid.ToString());
			CFPreferences.SetAppValue(PreferencesService.Items.hardwareGuid.ToString(), guid);
		}

		public string GetId()
		{
			return CFPreferences.GetAppValue(PreferencesService.Items.hardwareGuid.ToString()).ToString() ?? String.Empty;
		}
	}
}
