using System;
using System.Globalization;
using testXamarin.Models;
using testXamarin.Services;
using Xamarin.Forms;

namespace testXamarin.ViewModels
{
	class SettingsViewModel
	{
		public Action DisplayInvalidLoginPrompt;
		//public ICommand SubmitCommand { protected set; get; }

		public User User { get; set; }

		readonly string oldUsername;
		ILoginService _loginService;
		IBLEService _bleService;
		IWebSocketService _webSocket;

		public SettingsViewModel(ILoginService loginService, IBLEService bleService, IWebSocketService webSocket, ILoginDataStore _loginDataStore)
		{
			//SubmitCommand = new Command(OnSubmit);
			_loginService = loginService;
			_bleService = bleService;
			_webSocket = webSocket;
			User = _loginDataStore.GetCredentials();
			oldUsername = User?.Username;
		}
		public bool Submit()
		{
			if (_loginService.ReValidate(User.Username, User.Password, User.Away, User.TotalSilence , User.Language))
			{
				if (oldUsername != User.Username) {
					_webSocket.ResetDeviceInfo(User.Username);
				}
				if (!GlobalService.BleUnsupportedPlatforms.Contains(Device.RuntimePlatform))
				{
					_bleService.Stop();
					if (!User.Away)
						_bleService.Start();
				}

				AppResources.Culture = new CultureInfo(User.Language == "English"? "en": (User.Language == "French"? "fr": "es"));
				DependencyService.Get<ILocalize>().SetLocale(new CultureInfo((User.Language == "English" ? "en" : (User.Language == "French" ? "fr" : "es"))));

				MessagingCenter.Send<object, string>(this, MessagingCenterService.Items.UpdateLabel.ToString(), "Settings updated");
				return true;
			}
			else
			{
				DisplayInvalidLoginPrompt();
				return false;
			}
		}
	}
}
