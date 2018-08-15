using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;
using testXamarin.Views;
using Xamarin.Forms;
using Xamarin.Essentials;

namespace testXamarin.ViewModels
{
    class LoginViewModel : INotifyPropertyChanged
	{
		public Action DisplayInvalidLoginPrompt;
		public event PropertyChangedEventHandler PropertyChanged = delegate { };
		private string email;
		public string Email
		{
			get { return email; }
			set
			{
				email = value;
				PropertyChanged(this, new PropertyChangedEventArgs("Email"));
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
			Preferences.Remove("user");
			Preferences.Set("user", email);
			Preferences.Remove("password");
			Preferences.Set("password", password);
			//MasterDetailPage fpm = new MasterDetailPage();
			//fpm.Master = new ItemsView(); // You have to create a Master ContentPage()
			//fpm.Detail = new NavigationPage(new Detail()); // You have to create a Detail ContenPage()
			Application.Current.MainPage = new MainPage();
			//if (email != "macoratti@yahoo.com" || password != "secret")
			//{
			//	DisplayInvalidLoginPrompt();
			//}
		}
	}
}
