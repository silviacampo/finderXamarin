using System;
using Autofac;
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

			var builder = new ContainerBuilder();
			//builder.RegisterType<SomeType>().As<IService>();

			if (LoginService.IsValidated())
			{
				MainPage = new MainPage();
			}
			else
			{
				MainPage = new LoginPage();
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
