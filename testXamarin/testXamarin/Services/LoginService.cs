using System;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;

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

			return !WebSocketService.HasNetworkAccess() || WebSocketService.ConnectionOpen();
		}

		public static bool Validate(string username, string password) {

			if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
			{
				return false;
			}
			if (!WebSocketService.HasNetworkAccess())
			{
				SharedLoginDataStore.StoreCreadentials(username, password);
				return true;
			}
			bool open = Task.Run(() => WebSocketService.OpenConnection(username, password).Result).Result;
			if (open) {
				SharedLoginDataStore.StoreCreadentials(username, password);
			}
			return open;
		}
    }
}
