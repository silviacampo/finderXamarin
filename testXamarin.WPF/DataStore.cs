using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace testXamarin.WPF
{
	public class DataStore
	{
		Configuration configFile;
		KeyValueConfigurationCollection settings;

		protected string ReadAppSettings(string key)
		{
            configFile = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            settings = configFile.AppSettings.Settings;
            return settings[key]?.ToString();
		}

		protected void StoreAppSettings(string key, string value)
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
