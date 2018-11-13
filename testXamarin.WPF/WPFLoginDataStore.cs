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
		Configuration configFile;
		KeyValueConfigurationCollection settings;

		public WPFLoginDataStore()
		{
		}

		public void StoreCreadentials(string username, string password, bool away = false)
		{
			AddUpdateAppSettings(PreferencesService.Items.username.ToString(), username);
			AddUpdateAppSettings(PreferencesService.Items.password.ToString(), password);
			AddUpdateAppSettings(PreferencesService.Items.away.ToString(), away.ToString());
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
			AddUpdateAppSettings(PreferencesService.Items.username.ToString(), string.Empty);
			AddUpdateAppSettings(PreferencesService.Items.password.ToString(), string.Empty);
			AddUpdateAppSettings(PreferencesService.Items.away.ToString(), string.Empty);
		}

		private void AddUpdateAppSettings(string key, string value)
		{
			try
			{
				configFile = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
				settings = configFile.AppSettings.Settings;
				if (settings[key] == null)
				{
					settings.Add(key, value);
				}
				else
				{
					settings[key].Value = value;
				}
				configFile.Save(ConfigurationSaveMode.Modified);
				ConfigurationManager.RefreshSection(configFile.AppSettings.SectionInformation.Name);
			}
			catch (ConfigurationErrorsException)
			{
				Console.WriteLine("Error writing app settings");
			}
		}
	}
}
