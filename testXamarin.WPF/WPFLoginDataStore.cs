using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using testXamarin.Models;
using testXamarin.Services;
using testXamarin.WPF;
using Xamarin.Forms;

[assembly: Dependency(typeof(WPFLoginDataStore))]
namespace testXamarin.WPF
{
	public class WPFLoginDataStore : ISharedLoginDataStore
	{
		public WPFLoginDataStore()
		{
		}

		public void StoreCreadentials(string username, string password, bool away = false)
		{
			//Todo: think...when coming from login: always store away a false
			ConfigurationManager.AppSettings.Remove(PreferencesService.Items.username.ToString());
			ConfigurationManager.AppSettings.Add(PreferencesService.Items.username.ToString(), username);
			ConfigurationManager.AppSettings.Remove(PreferencesService.Items.password.ToString());
			ConfigurationManager.AppSettings.Add(PreferencesService.Items.password.ToString(), password);
			ConfigurationManager.AppSettings.Remove(PreferencesService.Items.away.ToString());
			ConfigurationManager.AppSettings.Add(PreferencesService.Items.away.ToString(), away.ToString());
		}

		public User GetCredentials()
		{
			var username = ConfigurationManager.AppSettings[PreferencesService.Items.username.ToString()]?.ToString() ?? String.Empty;
			var password = ConfigurationManager.AppSettings[PreferencesService.Items.password.ToString()]?.ToString() ?? String.Empty;
			bool away = ConfigurationManager.AppSettings[PreferencesService.Items.away.ToString()]?.ToString() == "true" ? true : false;
			return new User() { Username = username, Password = password, Away = away };
		}


		public void RemoveCredentials()
		{
			ConfigurationManager.AppSettings.Remove(PreferencesService.Items.username.ToString());
			ConfigurationManager.AppSettings.Remove(PreferencesService.Items.password.ToString());
			ConfigurationManager.AppSettings.Remove(PreferencesService.Items.away.ToString());
		}
	}
}
