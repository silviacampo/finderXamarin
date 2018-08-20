using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;

namespace testXamarin.Services
{
    public class LoginService
    {
		public static bool IsValidated() {
			var username = Preferences.Get(PreferencesService.Items.username.ToString(), String.Empty);
			var password = Preferences.Get(PreferencesService.Items.password.ToString(), String.Empty);

			if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)) {
				return false;
			}

			return WebSocketService.ConnectionOpen() || !WebSocketService.HasNetworkAccess();
		}

		public static bool Validate(string username, string password) {

			if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
			{
				return false;
			}
			if (!WebSocketService.HasNetworkAccess())
			{
				Preferences.Remove(PreferencesService.Items.username.ToString());
				Preferences.Set(PreferencesService.Items.username.ToString(), username);
				Preferences.Remove(PreferencesService.Items.password.ToString());
				Preferences.Set(PreferencesService.Items.password.ToString(), password);
				return true;
			}
			bool open = Task.Run(() => WebSocketService.OpenConnection(username, password).Result).Result;
			return open;
		}
    }
}
