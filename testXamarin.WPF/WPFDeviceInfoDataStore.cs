using System;
using testXamarin.Services;
using testXamarin.WPF;
using Xamarin.Forms;

[assembly: Dependency(typeof(WPFDeviceInfoDataStore))]
namespace testXamarin.WPF
{
	public class WPFDeviceInfoDataStore : DataStore, IDeviceInfoDataStore
	{
		public void StoreId(string guid)
		{
			StoreAppSettings(PreferencesService.Items.hardwareGuid.ToString(), guid);
		}

		public string GetId()
		{
			return ReadAppSettings(PreferencesService.Items.hardwareGuid.ToString()) ?? String.Empty;
		}
	}
}
