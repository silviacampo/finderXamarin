using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Xamarin.UITest;
using Xamarin.UITest.Queries;

namespace testXamarinUITest
{
	[TestFixture(Platform.Android)]
	[TestFixture(Platform.iOS)]
	public class Tests
	{
		IApp app;
		Platform platform;

		public Tests(Platform platform)
		{
			this.platform = platform;
		}

		[SetUp]
		public void BeforeEachTest()
		{
			app = AppInitializer.StartApp(platform);
		}

		//https://xamarinhelp.com/running-xamarin-uitests-locally/
		//https://docs.microsoft.com/en-us/appcenter/test-cloud/uitest/

		[Test]
		public void AppLaunches()
		{
			app.Screenshot("First screen.");
			app.EnterText("NameField", "asmus");
			app.Tap("SubmitButton");
		}

		//[Test]
		//public void MyFirstTest()
		//{
		//	var app = ConfigureApp
		//	  .Android
		//	  .ApkFile("MyApkFile.apk")
		//	  .StartApp();

		//	app.EnterText("NameField", "asmus");
		//	app.Tap("SubmitButton");
		//}
	}
}

