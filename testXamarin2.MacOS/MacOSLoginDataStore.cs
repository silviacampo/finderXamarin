using System;
using System.Collections.Generic;
using System.Text;
using CoreFoundation;
using Newtonsoft.Json;
using testXamarin.MacOS;
using testXamarin.Models;
using testXamarin.Services;
using Xamarin.Forms;

[assembly: Dependency(typeof(MacOSLoginDataStore))]
namespace testXamarin.MacOS
{
	public class MacOSLoginDataStore : ILoginDataStore
	{
		public MacOSLoginDataStore()
		{
		}

        public void StoreCreadentials(string username, string password, bool away = false, bool totalSilence = false, Language language = null)
        {
            string serialisedUser = JsonConvert.SerializeObject(new User { Username = username, Password = password, Away = away, TotalSilence = totalSilence, Language = language });
            try{
                CFPreferences.RemoveAppValue(PreferencesService.Items.user.ToString());
            }
            catch (Exception ex)
            {
                
            }
			CFPreferences.SetAppValue(PreferencesService.Items.user.ToString(), serialisedUser);
        }

		public User GetCredentials()
		{
            return JsonConvert.DeserializeObject<User>(CFPreferences.GetAppValue(PreferencesService.Items.user.ToString())?.ToString() ?? String.Empty);
		}


		public void RemoveCredentials()
		{
            try
            {
                CFPreferences.RemoveAppValue(PreferencesService.Items.user.ToString());
            }
            catch (Exception ex)
            {

            }
		}

        public void StoreMissingSubscription(bool missing)
        {
            User u = JsonConvert.DeserializeObject<User>(CFPreferences.GetAppValue(PreferencesService.Items.user.ToString())?.ToString() ?? String.Empty);
            if (u != null)
                u.MissingSubscription = missing;
            string serialisedUser = JsonConvert.SerializeObject(u);
            try
            {
                CFPreferences.RemoveAppValue(PreferencesService.Items.user.ToString());
            }
            catch (Exception ex)
            {

            }
            CFPreferences.SetAppValue(PreferencesService.Items.user.ToString(), serialisedUser);
        }
    }

}
