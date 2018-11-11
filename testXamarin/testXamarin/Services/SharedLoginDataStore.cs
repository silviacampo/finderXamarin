using System;
using System.Collections.Generic;
using System.Text;
using testXamarin.Models;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace testXamarin.Services
{
    public class SharedLoginDataStore : ISharedLoginDataStore
    {
        public SharedLoginDataStore()
        {
        }

        public void StoreCreadentials(string username, string password, bool away = false)
        {
            //Todo: think...when coming from login: always store away a false
            Preferences.Remove(PreferencesService.Items.username.ToString());
            Preferences.Set(PreferencesService.Items.username.ToString(), username);
            Preferences.Remove(PreferencesService.Items.password.ToString());
            Preferences.Set(PreferencesService.Items.password.ToString(), password);
            Preferences.Remove(PreferencesService.Items.away.ToString());
            Preferences.Set(PreferencesService.Items.away.ToString(), away);
        }

        public User GetCredentials() {
            if (Device.RuntimePlatform == "WPF") {
                return new User();
            }
            else {
                var username = Preferences.Get(PreferencesService.Items.username.ToString(), String.Empty);
                var password = Preferences.Get(PreferencesService.Items.password.ToString(), String.Empty);
                bool away = Preferences.Get(PreferencesService.Items.away.ToString(), false);
                return new User() { Username = username, Password = password, Away = away };
            }
            
        }
    

		public void RemoveCredentials()
		{
			Preferences.Remove(PreferencesService.Items.username.ToString());
			Preferences.Remove(PreferencesService.Items.password.ToString());
			Preferences.Remove(PreferencesService.Items.away.ToString());
		}
	}
}
