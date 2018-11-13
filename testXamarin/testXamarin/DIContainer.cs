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

		public static IWebSocketService WSService { get { return _container.Resolve<IWebSocketService>(); } }

		public static IBLEService BleService { get { return _container.Resolve<IBLEService>(); } }

		public static ILoginService LoginService { get { return _container.Resolve<ILoginService>(); } }

		public static void Initialize()
		{
			//https://kalcik.net/2015/09/10/xamarin-and-autofac-how-dependencyservice-and-dependency-injection-are-working-together/

			if (_container == null)
			{
				var builder = new ContainerBuilder();
				builder.RegisterType<GPSService>().As<IGPSService>().SingleInstance();
				builder.RegisterType<CompassService>().As<ICompassService>().SingleInstance();
				builder.RegisterType<SharedBaseDataStore>().As<IDataStore<Base>>().SingleInstance();
				builder.RegisterType<SharedCollarDataStore>().As<IDataStore<Collar>>().SingleInstance();
				builder.RegisterType<BLEService>().As<IBLEService>().SingleInstance();

				if (Device.RuntimePlatform == "WPF" || Device.RuntimePlatform == "MacOS")
				{
					builder.RegisterInstance(DependencyService.Get<ILoginDataStore>()).AsImplementedInterfaces().SingleInstance();
				}
				else
				{
					builder.RegisterType<SharedLoginDataStore>().As<ILoginDataStore>().SingleInstance();
				}

				if (Device.RuntimePlatform == "WPF" || Device.RuntimePlatform == "MacOS")
				{
					builder.RegisterInstance(DependencyService.Get<IDeviceInfoDataStore>()).AsImplementedInterfaces().SingleInstance();
				}
				else
				{
					builder.RegisterType<SharedDeviceInfoDataStore>().As<IDeviceInfoDataStore>().SingleInstance();
				}
				builder.RegisterType<WebSocketService>().As<IWebSocketService>().SingleInstance();
				builder.RegisterType<LoginService>().As<ILoginService>().SingleInstance();

				_container = builder.Build();
			}
		}
	}
}
