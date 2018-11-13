using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using testXamarin.Models;
using Xamarin.Essentials;

[assembly: Xamarin.Forms.Dependency(typeof(testXamarin.Services.SharedDeviceInfoDataStore))]
namespace testXamarin.Services
{
	public class SharedDeviceInfoDataStore: IDeviceInfoDataStore
	{

		public void StoreId(string guid)
		{
			Preferences.Remove(PreferencesService.Items.hardwareGuid.ToString());
			Preferences.Set(PreferencesService.Items.hardwareGuid.ToString(), guid);
		}

		public string GetId()
		{
			return Preferences.Get(PreferencesService.Items.hardwareGuid.ToString(), String.Empty);
		}
	}
}
