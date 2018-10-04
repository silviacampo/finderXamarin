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

		public void Logout()
		{
			webSocket.StopAsync();
		}

		public bool Validate(string username, string password, bool away = false) {

			// Todo: remove
			username = "SilviaCampo"; password = "As!123456";

			if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
			{
				return false;
			}
			if (!webSocket.HasNetworkAccess())
			{
				loginDataStore.StoreCreadentials(username, password, away);
				return true;
			}
			bool open = Task.Run(() => webSocket.OpenConnection(username, password).Result).Result;
			if (open || webSocket.HasServerDown()) {
				loginDataStore.StoreCreadentials(username, password);
			}
			return open || webSocket.HasServerDown();
		}
	}
}
