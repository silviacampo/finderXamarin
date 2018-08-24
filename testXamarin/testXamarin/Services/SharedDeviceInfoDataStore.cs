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
	public class SharedDeviceInfoDataStore
	{

		public static void StoreId(string Text)
		{
			Preferences.Remove(PreferencesService.Items.bases.ToString());
			Preferences.Set(PreferencesService.Items.bases.ToString(), Text);
		}
	}
}
