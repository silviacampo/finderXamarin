using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;
using testXamarin.Views;
using Xamarin.Forms;
using Xamarin.Essentials;
using testXamarin.Services;
using System.Threading.Tasks;
using testXamarin.Models;

namespace testXamarin.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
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

		ILoginService _loginService;

		public LoginViewModel(ILoginService loginService)
		{
			SubmitCommand = new Command(OnSubmit);
			_loginService = loginService;
		}
		public void OnSubmit()
		{
			var result = _loginService.Validate(username, password);
			if (result)
			{
				//TODO	
				//Task.Run(() => (new GPSService( new SharedGPSPointDataStore())).GetLastLocation());

                Application.Current.MainPage = new NavigationPage(new ItemsPage());
			}
			else
			{
				DisplayInvalidLoginPrompt();
			}
		}
	}
}
