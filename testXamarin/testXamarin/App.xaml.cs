using System;
//using Autofac;
using testXamarin.Services;
using testXamarin.Views;
using Xamarin.Forms;

//https://docs.microsoft.com/en-us/xamarin/xamarin-forms/app-fundamentals/app-lifecycle
namespace testXamarin
{
	public partial class App : Application
	{

		public App()
		{
			InitializeComponent();

			//var builder = new ContainerBuilder();
			//builder.RegisterInstance<ILoginService>(new LoginService()).SingleInstance();
			//builder.Build();

			if ((new LoginService(new WebSocketService(new SharedLoginDataStore()), new SharedLoginDataStore())).IsValidated())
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
