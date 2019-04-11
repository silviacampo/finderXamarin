using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using testXamarin.Models;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace testXamarin.Services
{
    public class LoginService: ILoginService
    {
		static IWebSocketService webSocket;
		ILoginDataStore loginDataStore;
		public LoginService(IWebSocketService _websocket, ILoginDataStore _loginDataStore) {
			webSocket = _websocket;
			loginDataStore = _loginDataStore;
		}

		public bool IsValidated() {
			User u = loginDataStore.GetCredentials();
			var username = string.Empty;
			var password = string.Empty;

			if (u != null) {
				username = u.Username;
				password = u.Password;

				AppResources.Culture = new CultureInfo(u.Language.Name);
				if (Device.RuntimePlatform == Device.Android || Device.RuntimePlatform == Device.iOS)
				{
					DependencyService.Get<ILocalize>().SetLocale(new CultureInfo(u.Language.Name));
				}
				else
				{
					Thread.CurrentThread.CurrentCulture = new CultureInfo(u.Language.Name);
					Thread.CurrentThread.CurrentUICulture = new CultureInfo(u.Language.Name);
				}
			}

			if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)) {
				return false;
			}

			return (!GlobalService.EssentialsUnsupportedPlatforms.Contains(Device.RuntimePlatform) && !webSocket.HasNetworkAccess()) || webSocket.HasConnectionOpen();
		}

		public bool Validate(string username, string password)
		{
			return Task.Run(async () =>
			{
				var result = await Login(username, password);
				if (result)
				{
					User u = loginDataStore.GetCredentials();
					if (u == null)
					{
						loginDataStore.StoreCreadentials(username, password);
					}
					else
					{
						loginDataStore.StoreCreadentials(username, password, u.Away, u.TotalSilence, u.Language);
					}
					
				}
				return result;
			}).Result;
		}

		public bool ReValidate(string username, string password, bool away = false, bool totalSilence = false, Language language = null)
		{
			return Task.Run(async () =>
			{
				await Logout();
				var result = await Login(username, password);
				if (result)
					loginDataStore.StoreCreadentials(username, password, away, totalSilence, language);
				return result;
			}).Result;
		}

		private async Task<bool> Login(string username, string password)
		{
			if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
			{
				return false;
			}
			if (!GlobalService.EssentialsUnsupportedPlatforms.Contains(Device.RuntimePlatform) && !webSocket.HasNetworkAccess())
			{
				return true;
			}
			bool open = await webSocket.OpenConnection(username, password);
			if (open)
			{
				return true;
			}
			else
			{
				return false;
			}

		}

		private async Task Logout()
		{
			await webSocket.StopAsync();
		}

	}
}
