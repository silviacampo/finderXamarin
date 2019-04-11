using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Windows.Input;
using testXamarin.Models;
using testXamarin.Services;
using Xamarin.Forms;

namespace testXamarin.ViewModels
{
	class SettingsViewModel
	{
		public Action DisplayInvalidLoginPrompt;
		public Action NavigateToMainPage;
		public ICommand SubmitCommand { protected set; get; }

		public User User { get; set; }
		public List<Language> Languages { get; set; }
		public bool IsWPF { get; set; }

		readonly string oldUsername;
		ILoginService _loginService;
		IBLEService _bleService;
		IWebSocketService _webSocket;

		public SettingsViewModel(ILoginService loginService, IBLEService bleService, IWebSocketService webSocket, ILoginDataStore _loginDataStore)
		{
			SubmitCommand = new Command(OnSubmit);
			_loginService = loginService;
			_bleService = bleService;
			_webSocket = webSocket;
			User = _loginDataStore.GetCredentials();
			Languages = new List<Language> { new Language { Name = "en", DisplayName = AppResources.EnglishOpt }, new Language { Name = "fr", DisplayName = AppResources.FrenchOpt }, new Language { Name = "es", DisplayName = AppResources.SpanishOpt } };
			IsWPF = (Device.RuntimePlatform == Device.WPF);

			oldUsername = User?.Username;
		}
		public void OnSubmit()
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

				AppResources.Culture = new CultureInfo(User.Language.Name);
				if (Device.RuntimePlatform == Device.Android || Device.RuntimePlatform == Device.iOS)
				{
					DependencyService.Get<ILocalize>().SetLocale(new CultureInfo(User.Language.Name));
				}
				else
				{
					Thread.CurrentThread.CurrentCulture = new CultureInfo(User.Language.Name);
					Thread.CurrentThread.CurrentUICulture = new CultureInfo(User.Language.Name);
				}

				MessagingCenter.Send<object, string>(this, MessagingCenterService.Items.UpdateLabel.ToString(), "Settings updated");
				NavigateToMainPage();
			}
			else
			{
				DisplayInvalidLoginPrompt();
			}
		}
	}
}
