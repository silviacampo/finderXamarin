using System;
using System.IO;
using System.Linq;
using Xamarin.UITest;
using Xamarin.UITest.Queries;

namespace testXamarinUITest
{
	public class AppInitializer
	{
		public static IApp StartApp(Platform platform)
		{
			if (platform == Platform.Android)
			{
				return ConfigureApp
					.Android
					.ApkFile("../../../testXamarin.Android/bin/Debug/com.companyname.testXamarin.apk")
					.StartApp();
			}

			return ConfigureApp
				.iOS
				.AppBundle("../../../iOSAppProject/bin/iPhoneSimulator/Debug/iosapp.app")
				.StartApp();
		}
	}
}

