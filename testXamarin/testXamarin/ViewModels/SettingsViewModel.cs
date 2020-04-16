using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Input;
using testXamarin.Models;
using testXamarin.Services;
using Xamarin.Forms;

namespace testXamarin.ViewModels
{
	class SettingsViewModel : BaseViewModel
	{
		public Action DisplayInvalidLoginPrompt;
		public Action NavigateToMainPage;
		public ICommand SubmitCommand { protected set; get; }

		public User User { get; set; }
		public List<Language> Languages { get; set; }
		public bool IsMobile { get; set; }

		readonly string oldUsername;
		ILoginService _loginService;
		IBLEService _bleService;
		IWebSocketService _webSocket;

		public SettingsViewModel(ILoginService loginService, IBLEService bleService, IWebSocketService webSocket, ILoginDataStore _loginDataStore)
		{
			Title = AppResources.SettingsTitle;

			SubmitCommand = new Command(OnSubmit);
			_loginService = loginService;
			_bleService = bleService;
			_webSocket = webSocket;
			
			Languages = new List<Language> { new Language { Name = GlobalService.EnCulture, DisplayName = AppResources.EnglishOpt }, new Language { Name = GlobalService.FrCulture, DisplayName = AppResources.FrenchOpt }, new Language { Name = GlobalService.EsCulture, DisplayName = AppResources.SpanishOpt } };
			IsMobile = !(Device.RuntimePlatform == Device.WPF || Device.RuntimePlatform == Device.macOS);
			User = _loginDataStore.GetCredentials();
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

				ILocalize localize = DIContainer.Localize;
				CultureInfo ci = new CultureInfo(User.Language?.Name ?? GlobalService.DefaultCulture);
				AppResources.Culture = ci; // set the RESX for resource localization
				localize.SetLocale(ci); // set the Thread for locale-aware methods

				MessagingCenter.Send<object, string>(this, MessagingCenterService.Items.UpdateLabel.ToString(), AppResources.SettingsUpdatedMsg);
				NavigateToMainPage();
			}
			else
			{
				DisplayInvalidLoginPrompt();
			}
		}
	}
}
