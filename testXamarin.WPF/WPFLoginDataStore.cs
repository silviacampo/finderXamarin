using System;
using System.Configuration;
using testXamarin.Models;
using testXamarin.Services;
using testXamarin.WPF;
using Xamarin.Forms;

[assembly: Dependency(typeof(WPFLoginDataStore))]
namespace testXamarin.WPF
{
	public class WPFLoginDataStore : DataStore, ISharedLoginDataStore
	{
		public WPFLoginDataStore()
		{
		}

		public void StoreCreadentials(string username, string password, bool away = false)
		{
			StoreAppSettings(PreferencesService.Items.username.ToString(), username);
			StoreAppSettings(PreferencesService.Items.password.ToString(), password);
			StoreAppSettings(PreferencesService.Items.away.ToString(), away.ToString());
		}

		public User GetCredentials()
		{
			var username = ReadAppSettings(PreferencesService.Items.username.ToString()) ?? String.Empty;
			var password = ReadAppSettings(PreferencesService.Items.password.ToString()) ?? String.Empty;
			bool away = ReadAppSettings(PreferencesService.Items.away.ToString()) == "true" ? true : false;
			return new User() { Username = username, Password = password, Away = away };
		}


		public void RemoveCredentials()
		{
			StoreAppSettings(PreferencesService.Items.username.ToString(), string.Empty);
			StoreAppSettings(PreferencesService.Items.password.ToString(), string.Empty);
			StoreAppSettings(PreferencesService.Items.away.ToString(), string.Empty);
		}
	}
}
