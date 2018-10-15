using System;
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
		ILoginService _loginService;
		IBLEService _bleService;

		public SettingsViewModel(ILoginService loginService, IBLEService bleService, ISharedLoginDataStore _loginDataStore)
		{
			//SubmitCommand = new Command(OnSubmit);
			_loginService = loginService;
			_bleService = bleService;
			User = _loginDataStore.GetCredentials();
		}
		public bool Submit()
		{
			if (_loginService.ReValidate(User.Username, User.Password, User.Away))
			{
				_bleService.Stop();
				if (!User.Away)
					_bleService.Start();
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
