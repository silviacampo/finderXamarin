using System;
using System.Collections.Generic;
using System.Text;
using CoreFoundation;
using testXamarin.MacOS;
using testXamarin.Models;
using testXamarin.Services;
using Xamarin.Forms;

[assembly: Dependency(typeof(MacOSLoginDataStore))]
namespace testXamarin.MacOS
{
	public class MacOSLoginDataStore : ISharedLoginDataStore
	{
		public MacOSLoginDataStore()
		{
		}

		public void StoreCreadentials(string username, string password, bool away = false)
		{
			//Todo: think...when coming from login: always store away a false
			CFPreferences.RemoveAppValue(PreferencesService.Items.username.ToString());
			CFPreferences.SetAppValue(PreferencesService.Items.username.ToString(), username);
			CFPreferences.RemoveAppValue(PreferencesService.Items.password.ToString());
			CFPreferences.SetAppValue(PreferencesService.Items.password.ToString(), password);
			CFPreferences.RemoveAppValue(PreferencesService.Items.away.ToString());
			CFPreferences.SetAppValue(PreferencesService.Items.away.ToString(), away);
		}

		public User GetCredentials()
		{
			var username = CFPreferences.GetAppValue(PreferencesService.Items.username.ToString())?.ToString()?? String.Empty;
			var password = CFPreferences.GetAppValue(PreferencesService.Items.password.ToString())?.ToString()?? String.Empty;
			bool away = CFPreferences.GetAppValue(PreferencesService.Items.away.ToString())?.ToString() == "true"? true: false;
			return new User() { Username = username, Password = password, Away = away };
		}


		public void RemoveCredentials()
		{
			CFPreferences.RemoveAppValue(PreferencesService.Items.username.ToString());
			CFPreferences.RemoveAppValue(PreferencesService.Items.password.ToString());
			CFPreferences.RemoveAppValue(PreferencesService.Items.away.ToString());
		}
	}

}
