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
			IWebSocketService webSocket = new WebSocketService(sharedLoginDataStore, baseDataStore, collarDataStore);
			webSocket.Start();
			webSocket.StartCheckingConnectivity();
			ILoginService loginService = new LoginService(webSocket, sharedLoginDataStore);

			if (loginService.IsValidated())
			{
				MainPage = new NavigationPage(new ItemsPage());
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
            //BackGroundSync background = new BackGroundSync();
            //background.Start();
		}

		protected override void OnResume ()
		{
            // Handle when your app resumes
            //VibrationService.VibrateLong();
		}
	}
}
