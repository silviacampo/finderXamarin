using System;
using testXamarin.Models;
using testXamarin.Services;
using Xamarin.Forms;
using System.Threading.Tasks;
using System.Windows.Input;

namespace testXamarin.ViewModels
{
	class SettingsViewModel
	{
		public Action DisplayInvalidLoginPrompt;
        public Action NavigateToMainPage;
		public ICommand SubmitCommand { protected set; get; }

		public User User { get; set; }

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
			oldUsername = User.Username;
		}
		public async void OnSubmit()
		{
            bool result = await _loginService.ReValidate(User.Username, User.Password, User.Away, User.TotalSilence);
            if (result)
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
