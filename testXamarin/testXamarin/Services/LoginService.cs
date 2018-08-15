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
			return false;
		}

		public static bool Validate(string username, string password) {
			Preferences.Remove("username");
			Preferences.Set("username", username);
			Preferences.Remove("password");
			Preferences.Set("password", password);
			return true;
		}
    }
}
