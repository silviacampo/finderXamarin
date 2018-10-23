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
		private static IContainer _container;

		public static IGPSService GPSService { get {  return _container.Resolve<IGPSService>(); } }

		public static ICompassService CompassService { get { return _container.Resolve<ICompassService>(); } }

		public static ISharedLoginDataStore LoginDataStore { get { return _container.Resolve<ISharedLoginDataStore>(); } }

		public static IDataStore<Base> BaseDataStore { get { return _container.Resolve<IDataStore<Base>>(); } }

		public static IDataStore<Collar> CollarDataStore { get { return _container.Resolve<IDataStore<Collar>>(); } }

		public static IWebSocketService WSService { get { return _container.Resolve<IWebSocketService>(); } }

		public static IBLEService BleService { get { return _container.Resolve<IBLEService>(); } }

		public static ILoginService LoginService { get { return _container.Resolve<ILoginService>(); } }

		public App()
		{
			InitializeComponent();

			InitializeDIContainer();

			IWebSocketService webSocket = WSService;
			webSocket.Start();
			webSocket.StartCheckingConnectivity();
			ILoginService loginService = new LoginService(webSocket, LoginDataStore);

			if (loginService.IsValidated())
			{
				MainPage = new NavigationPage(new ItemsPage());
			}
			else
			{
				MainPage = new LoginPage();
			}
		}

		private void InitializeDIContainer()
		{
			var builder = new ContainerBuilder();
			builder.RegisterType<GPSService>().As<IGPSService>().SingleInstance();
			builder.RegisterType<CompassService>().As<ICompassService>().SingleInstance();
			builder.RegisterType<SharedBaseDataStore>().As<IDataStore<Base>>().SingleInstance();
			builder.RegisterType<SharedCollarDataStore>().As<IDataStore<Collar>>().SingleInstance();
			builder.RegisterType<BLEService>().As<IBLEService>().SingleInstance();
			builder.RegisterType<SharedLoginDataStore>().As<ISharedLoginDataStore>().SingleInstance();
			builder.RegisterType<WebSocketService>().As<IWebSocketService>().SingleInstance();
			builder.RegisterType<LoginService>().As<ILoginService>().SingleInstance();

			_container = builder.Build();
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
