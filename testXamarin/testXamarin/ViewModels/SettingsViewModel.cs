using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;
using testXamarin.Services;
using Xamarin.Forms;

namespace testXamarin.ViewModels
{
    class SettingsViewModel : INotifyPropertyChanged
	{
		public Action DisplayInvalidLoginPrompt;
		public event PropertyChangedEventHandler PropertyChanged = delegate { };
		private string username;
		public string Username
		{
			get { return username; }
			set
			{
				username = value;
				PropertyChanged(this, new PropertyChangedEventArgs("Username"));
			}
		}

		private string password;
		public string Password
		{
			get { return password; }
			set
			{
				password = value;
				PropertyChanged(this, new PropertyChangedEventArgs("Password"));
			}
		}

		private bool away;
		public bool Away
		{
			get { return away; }
			set
			{
				away = value;
				PropertyChanged(this, new PropertyChangedEventArgs("Away"));
			}
		}

		public ICommand SubmitCommand { protected set; get; }

		ILoginService _loginService;

		public SettingsViewModel(ILoginService loginService)
		{
			SubmitCommand = new Command(OnSubmit);
			_loginService = loginService;
		}
		public void OnSubmit()
		{
			_loginService.Logout();
			var result = _loginService.Validate(Username, Password, Away);
			if (result)
			{
				//await Navigation.PopModalAsync();
			}
			else
			{
				DisplayInvalidLoginPrompt();
			}
		}
	}
}
