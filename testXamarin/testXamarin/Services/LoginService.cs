using System.Globalization;
using System.Threading.Tasks;
using testXamarin.Models;
using Xamarin.Forms;

namespace testXamarin.Services
{
	public class LoginService: ILoginService
    {
		static IWebSocketService webSocket;
		ILoginDataStore loginDataStore;
		ILocalize localize;
		public LoginService(IWebSocketService _websocket, ILoginDataStore _loginDataStore, ILocalize _localize) {
			webSocket = _websocket;
			loginDataStore = _loginDataStore;
			localize = _localize;
		}

		public bool IsValidated() {
			User u = loginDataStore.GetCredentials();
			var username = string.Empty;
			var password = string.Empty;

			if (u != null) {
				username = u.Username;
				password = u.Password;
				
                CultureInfo ci;
                if (u.Language != null) {
                    ci = new CultureInfo(u.Language.Name);
                }
                else {
                    ci = localize.GetCurrentCultureInfo();
                }
				
				AppResources.Culture = ci; // set the RESX for resource localization
				localize.SetLocale(ci); // set the Thread for locale-aware methods
			}

			if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)) {
				return false;
			}
			//phone without internet or desktop connected to network
			return (webSocket.IsOffline() || webSocket.HasConnectionOpen());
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
			//Missing Credentials
			if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
			{
				return false;
			}
			//A phone without connectivity
			if (!GlobalService.EssentialsUnsupportedPlatforms.Contains(Device.RuntimePlatform) && !webSocket.HasNetworkAccess())
			{
				return true;
			}
			//Try connect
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
