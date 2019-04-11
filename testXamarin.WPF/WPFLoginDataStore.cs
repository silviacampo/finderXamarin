using System;
using System.Configuration;
using Newtonsoft.Json;
using testXamarin.Models;
using testXamarin.Services;
using testXamarin.WPF;
using Xamarin.Forms;

[assembly: Dependency(typeof(WPFLoginDataStore))]
namespace testXamarin.WPF
{
	public class WPFLoginDataStore : DataStore, ILoginDataStore
	{
		public WPFLoginDataStore()
		{
		}

		public void StoreCreadentials(string username, string password, bool away = false, bool totalSilence = false, Language language = null)
		{
			string serialisedUser = JsonConvert.SerializeObject(new User { Username = username, Password = password, Away = away, TotalSilence = totalSilence, Language = language });
			StoreAppSettings(PreferencesService.Items.user.ToString(), serialisedUser);
		}

		public User GetCredentials()
		{
			return JsonConvert.DeserializeObject<User>(ReadAppSettings(PreferencesService.Items.user.ToString()) ?? String.Empty);
		}


		public void RemoveCredentials()
		{
			StoreAppSettings(PreferencesService.Items.user.ToString(), string.Empty);
		}

		public void StoreMissingSubscription(bool missing)
		{
			User u = JsonConvert.DeserializeObject<User>(ReadAppSettings(PreferencesService.Items.user.ToString()) ?? String.Empty);
			if (u != null)
				u.MissingSubscription = missing;
			string serialisedUser = JsonConvert.SerializeObject(u);
			StoreAppSettings(PreferencesService.Items.user.ToString(), serialisedUser);
		}
	}
}
