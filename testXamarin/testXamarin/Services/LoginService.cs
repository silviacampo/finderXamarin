using System;
using System.Threading.Tasks;
using Xamarin.Essentials;

namespace testXamarin.Services
{
    public class LoginService
    {
		public static bool IsValidated() {
			var username = Preferences.Get(PreferencesService.Items.username.ToString(), String.Empty);
			var password = Preferences.Get(PreferencesService.Items.password.ToString(), String.Empty);

			// Device Model (SMG-950U, iPhone10,6)
			var device = DeviceInfo.Model;

			// Manufacturer (Samsung)
			var manufacturer = DeviceInfo.Manufacturer;

			// Device Name (Motz's iPhone)
			var deviceName = DeviceInfo.Name;

			// Operating System Version Number (7.0) //not in ios
			var version = DeviceInfo.VersionString;

			// Platform (Android)
			var platform = DeviceInfo.Platform;

			// Idiom (Phone)
			var idiom = DeviceInfo.Idiom;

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
