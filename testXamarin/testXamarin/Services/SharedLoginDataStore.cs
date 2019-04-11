using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using testXamarin.Models;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace testXamarin.Services
{
    public class SharedLoginDataStore : ILoginDataStore
    {
        public SharedLoginDataStore()
        {
        }

        public void StoreCreadentials(string username, string password, bool away = false, bool totalSilence = false, Language language = null)
        {
			string serialisedUser = JsonConvert.SerializeObject(new User { Username = username, Password = password, Away = away, TotalSilence = totalSilence, Language = language });
			Preferences.Remove(PreferencesService.Items.user.ToString());
            Preferences.Set(PreferencesService.Items.user.ToString(), serialisedUser);
        }

        public User GetCredentials() {
			return JsonConvert.DeserializeObject<User>(Preferences.Get(PreferencesService.Items.user.ToString(), String.Empty));
		}
    

		public void RemoveCredentials()
		{
			Preferences.Remove(PreferencesService.Items.user.ToString());
		}

		public void StoreMissingSubscription(bool missing)
		{
			User u =JsonConvert.DeserializeObject<User>(Preferences.Get(PreferencesService.Items.user.ToString(), String.Empty));
			u.MissingSubscription = missing;
			string serialisedUser = JsonConvert.SerializeObject(u);
			Preferences.Remove(PreferencesService.Items.user.ToString());
			Preferences.Set(PreferencesService.Items.user.ToString(), serialisedUser);
		}
	}
}
