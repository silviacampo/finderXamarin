using System;
using System.Collections.Generic;
using System.Text;
using Autofac;
using testXamarin.Models;
using testXamarin.Services;
using Xamarin.Forms;

namespace testXamarin
{
    public static class DIContainer
    {
		private static IContainer _container;

		public static IGPSService GPSService { get { return _container.Resolve<IGPSService>(); } }

		public static ICompassService CompassService { get { return _container.Resolve<ICompassService>(); } }

		public static ILoginDataStore LoginDataStore { get { return _container.Resolve<ILoginDataStore>(); } }

		public static IDataStore<Base> BaseDataStore { get { return _container.Resolve<IDataStore<Base>>(); } }

		public static IDataStore<Collar> CollarDataStore { get { return _container.Resolve<IDataStore<Collar>>(); } }

		public static IDeviceInfoDataStore DeviceInfoDataStore { get { return _container.Resolve<IDeviceInfoDataStore>(); } }

		public static IDownloadFileService DownloadFileService { get { return _container.Resolve<IDownloadFileService>(); } }

		public static IVibrationService VibrationService { get { return _container.Resolve<IVibrationService>(); } }

		public static IWebSocketService WSService { get { return _container.Resolve<IWebSocketService>(); } }

		public static IBLEService BleService { get { return _container.Resolve<IBLEService>(); } }

		public static IUSBService UsbService { get { return _container.Resolve<IUSBService>(); } }

		public static ILoginService LoginService { get { return _container.Resolve<ILoginService>(); } }

		public static IGPSPointDataStore GPSPointDataStore { get { return _container.Resolve<IGPSPointDataStore>(); } }

		public static ILocalize Localize { get { return _container.Resolve<ILocalize>(); } }

		public static ILogManager LogManager { get { return _container.Resolve<ILogManager>(); } }

		public static INotificationService NotificationService { get { return _container.Resolve<INotificationService>(); } }

		public static void Initialize()
		{
			if (_container == null)
			{
				var builder = new ContainerBuilder();

				if (GlobalService.EssentialsUnsupportedPlatforms.Contains(Device.RuntimePlatform))
				{
					//https://kalcik.net/2015/09/10/xamarin-and-autofac-how-dependencyservice-and-dependency-injection-are-working-together/
					builder.RegisterInstance(DependencyService.Get<IDataStore<Base>>()).AsImplementedInterfaces().SingleInstance();
					builder.RegisterInstance(DependencyService.Get<IDataStore<Collar>>()).AsImplementedInterfaces().SingleInstance();
					builder.RegisterInstance(DependencyService.Get<ILoginDataStore>()).AsImplementedInterfaces().SingleInstance();
					builder.RegisterInstance(DependencyService.Get<IDeviceInfoDataStore>()).AsImplementedInterfaces().SingleInstance();
					builder.RegisterInstance(DependencyService.Get<IGPSPointDataStore>()).AsImplementedInterfaces().SingleInstance();
				}
				else
				{
					builder.RegisterType<SharedBaseDataStore>().As<IDataStore<Base>>().SingleInstance();
					builder.RegisterType<SharedCollarDataStore>().As<IDataStore<Collar>>().SingleInstance();
					builder.RegisterType<SharedLoginDataStore>().As<ILoginDataStore>().SingleInstance();
					builder.RegisterType<SharedDeviceInfoDataStore>().As<IDeviceInfoDataStore>().SingleInstance();
					builder.RegisterType<SharedGPSPointDataStore>().As < IGPSPointDataStore>().SingleInstance();
					builder.RegisterType<GPSService>().As<IGPSService>().SingleInstance();
					builder.RegisterType<CompassService>().As<ICompassService>().SingleInstance();
				}

				builder.RegisterType<SharedDownloadFileService>().As<IDownloadFileService>().SingleInstance();
				if (GlobalService.UBBSupportedPlatforms.Contains(Device.RuntimePlatform))
				{
					builder.RegisterInstance(DependencyService.Get<IUSBService>()).AsImplementedInterfaces().SingleInstance();
				}
                if (!GlobalService.BleUnsupportedPlatforms.Contains(Device.RuntimePlatform))
                {
					builder.RegisterType<BLEService>().As<IBLEService>().SingleInstance();
				}

				if (GlobalService.CurrentCultureNotFromCurrentThreadPlatforms.Contains(Device.RuntimePlatform)) {
					builder.RegisterInstance(DependencyService.Get<ILocalize>()).AsImplementedInterfaces().SingleInstance();
				}
				else {
					builder.RegisterType<SharedLocalize>().As<ILocalize>().SingleInstance();
				}
				
				builder.RegisterType<VibrationService>().As<IVibrationService>().SingleInstance();
				builder.RegisterType<WebSocketService>().As<IWebSocketService>().SingleInstance();
				builder.RegisterType<LoginService>().As<ILoginService>().SingleInstance();
			
				builder.RegisterInstance(DependencyService.Get<ILogManager>()).AsImplementedInterfaces().SingleInstance();
				builder.RegisterInstance(DependencyService.Get<INotificationService>()).AsImplementedInterfaces().SingleInstance();
				

				_container = builder.Build();
			}
		}
	}
}
