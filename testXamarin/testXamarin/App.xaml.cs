using System;
using testXamarin.Models;
using Autofac;
using testXamarin.Services;
using testXamarin.Views;
using Xamarin.Forms;
using System.Globalization;

//https://docs.microsoft.com/en-us/xamarin/xamarin-forms/app-fundamentals/app-lifecycle
namespace testXamarin
{
	public partial class App : Application
	{
		public App()
		{
			InitializeComponent();

			DIContainer.Initialize();
			//AppResources.Culture = new CultureInfo("fr");
			//DependencyService.Get<ILocalize>().SetLocale(new CultureInfo("fr"));
			//var test = AppResources.test;
			//https://docs.microsoft.com/en-us/xamarin/xamarin-forms/app-fundamentals/localization/text?tabs=windows#localizing-platform-specific-elements
			if (Device.RuntimePlatform == Device.iOS || Device.RuntimePlatform == Device.Android || Device.RuntimePlatform == Device.WPF)
			{
				var ci = DependencyService.Get<ILocalize>().GetCurrentCultureInfo();
				AppResources.Culture = ci; // set the RESX for resource localization
				DependencyService.Get<ILocalize>().SetLocale(ci); // set the Thread for locale-aware methods
			}
			//test = AppResources.test;
			IWebSocketService webSocket = DIContainer.WSService;
			webSocket.Start();

			if (!GlobalService.EssentialsUnsupportedPlatforms.Contains(Device.RuntimePlatform))
                webSocket.StartCheckingConnectivity();

			ILoginService loginService = new LoginService(webSocket, DIContainer.LoginDataStore);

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
