using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;
using testXamarin.Views;
using Xamarin.Forms;
using Xamarin.Essentials;
using testXamarin.Services;

namespace testXamarin.ViewModels
{
    class LoginViewModel : INotifyPropertyChanged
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
		public ICommand SubmitCommand { protected set; get; }
		public LoginViewModel()
		{
			SubmitCommand = new Command(OnSubmit);
		}
		public void OnSubmit()
		{
			if (LoginService.Validate(username, password))
			{
				Application.Current.MainPage = new MainPage();
			}
			else
			{
				DisplayInvalidLoginPrompt();
			}
		}
	}
}
