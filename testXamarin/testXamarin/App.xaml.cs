using System;
using testXamarin.Models;
using Autofac;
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

			DIContainer.Initialize();

			IWebSocketService webSocket = DIContainer.WSService;
			webSocket.Start();

			if (!GlobalService.EssentialsUnsupportedPlatforms.Contains(Device.RuntimePlatform))
                webSocket.StartCheckingConnectivity();

			ILoginService loginService = new LoginService(webSocket, DIContainer.LoginDataStore);
			//Todo
			SharedDownloadFileService s = new SharedDownloadFileService();
			//s.DownloadFile("/device/download?type=1&filename=mgaoffline1.ubx");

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
