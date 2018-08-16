using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Essentials;

namespace testXamarin.Services
{
    public class WebSocketService
    {
		public static bool ConnectionOpen() {
			
			return false;
		}

		public static bool HasNetworkAccess() {

			return Connectivity.NetworkAccess == NetworkAccess.Internet;
		}


		//can open connection if can login
		public static bool OpenConnection(string username, string password) {
			return true;
		}


		public static void Start()
		{
			if (!ConnectionOpen()) {
				var username = Preferences.Get(PreferencesService.Items.username.ToString(), String.Empty);
				var password = Preferences.Get(PreferencesService.Items.password.ToString(), String.Empty);

				if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
				{
					return;
				}
				OpenConnection(username,password);
			}
		}
	}
}
