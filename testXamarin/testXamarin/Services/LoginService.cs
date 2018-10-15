using System;
using System.Threading.Tasks;
using testXamarin.Models;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace testXamarin.Services
{
    public class LoginService: ILoginService
    {
		static IWebSocketService webSocket;
		ISharedLoginDataStore loginDataStore;
		public LoginService(IWebSocketService _websocket, ISharedLoginDataStore _loginDataStore) {
			webSocket = _websocket;
			loginDataStore = _loginDataStore;
		}

		public bool IsValidated() {
			User u = loginDataStore.GetCredentials();
			var username = u.Username;
			var password = u.Password;			

			if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)) {
				return false;
			}

			return !webSocket.HasNetworkAccess() || webSocket.HasConnectionOpen();
		}

		public bool Validate(string username, string password, bool away = false)
		{
			return Task.Run(async () =>
			{
				var result = await Login(username, password, away);
				if (result)
					loginDataStore.StoreCreadentials(username, password, away);
				return result;
			}).Result;
		}

		public bool ReValidate(string username, string password, bool away = false)
		{
			return Task.Run(async () =>
			{
				await Logout();
				var result = await Login(username, password, away);
				if (result)
					loginDataStore.StoreCreadentials(username, password, away);
				return result;
			}).Result;
		}

		private async Task<bool> Login(string username, string password, bool away = false)
		{
			// Todo: remove
			//username = "SilviaCampo"; password = "As!123456";

			if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
			{
				return false;
			}
			if (!webSocket.HasNetworkAccess())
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
