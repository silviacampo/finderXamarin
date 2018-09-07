using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Essentials;

namespace testXamarin.Services
{
    class SharedLoginDataStore
    {
		public static void StoreCreadentials(string username, string password)
		{
			Preferences.Remove(PreferencesService.Items.username.ToString());
			Preferences.Set(PreferencesService.Items.username.ToString(), username);
			Preferences.Remove(PreferencesService.Items.password.ToString());
			Preferences.Set(PreferencesService.Items.password.ToString(), password);
		}

		public static Tuple<string, string> GetCredentials() {
			var username = Preferences.Get(PreferencesService.Items.username.ToString(), String.Empty);
			var password = Preferences.Get(PreferencesService.Items.password.ToString(), String.Empty);
			return new Tuple<string, string>(username, password);
		}
	}
}
