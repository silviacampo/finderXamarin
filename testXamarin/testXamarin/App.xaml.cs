using System;
using testXamarin.Services;
using testXamarin.Views;
using Xamarin.Forms;

namespace testXamarin
{
	public partial class App : Application
	{

		public App()
		{
			InitializeComponent();

			if (LoginService.IsValidated())
			{
				MainPage = new MainPage();
			}
			else
			{
				MainPage = new LoginPage(); //ChatPage("silvia");  
			}
		}

		protected override void OnStart ()
		{
			// Handle when your app starts
		}

		protected override void OnSleep ()
		{
			// Handle when your app sleeps
		}

		protected override void OnResume ()
		{
			// Handle when your app resumes
		}
	}
}
