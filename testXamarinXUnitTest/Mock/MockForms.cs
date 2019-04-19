using Xamarin.Forms;

namespace testXamarinXUnitTest.Mock
{
	public class MockForms
	{
		public static void Init()
		{
			Device.Info = new MockDeviceInfo();
			Device.PlatformServices = new MockPlatformServices();
			DependencyService.Register<MockResourcesProvider>();
			DependencyService.Register<MockDeserializer>();
		}

		public static void Platform(string platform) {
			((MockPlatformServices)Device.PlatformServices).RuntimePlatform = platform;
		}
	}
}
