using System;
using testXamarin.Models;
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
			ISharedLoginDataStore sharedLoginDataStore = new SharedLoginDataStore();
			IDataStore<Base> baseDataStore = new SharedBaseDataStore();
			IDataStore<Collar> collarDataStore = new SharedCollarDataStore();
			if ((new LoginService(new WebSocketService(sharedLoginDataStore, baseDataStore, collarDataStore), sharedLoginDataStore)).IsValidated())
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
