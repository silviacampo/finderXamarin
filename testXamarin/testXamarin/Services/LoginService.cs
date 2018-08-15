using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Essentials;

namespace testXamarin.Services
{
    public class LoginService
    {
		public static bool IsValidated() {
			var username = Preferences.Get("username", String.Empty);
			var password = Preferences.Get("password", String.Empty);

			if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)) {
				return false;
			}

			return WebSocketService.OpenConnection(username, password);
		}

		public static bool Validate(string username, string password) {

			if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
			{
				return false;
			}
			if (WebSocketService.OpenConnection(username, password))
			{
				Preferences.Remove("username");
				Preferences.Set("username", username);
				Preferences.Remove("password");
				Preferences.Set("password", password);
				return true;
			}
			return false;
		}
    }
}
