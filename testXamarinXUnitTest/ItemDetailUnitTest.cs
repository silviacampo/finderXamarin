using testXamarin.Models;
using testXamarin.Services;
using testXamarin.ViewModels;
using testXamarinXUnitTest.Mock;
using Xamarin.Forms;
using Xunit;

namespace testXamarinXUnitTest
{
	public class ItemDetailUnitTest
    {
		public ItemDetailUnitTest()
		{
			MockForms.Init();
		}

		[Fact]
		public void GetMapUrlTest()
		{
			var collar = new Collar { CollarNumber = 1, Name="Peppa", IsConnected= true, IsGPSConnected= false, Battery=100, Radio=90 };
			ILoginDataStore loginDataStore = new MockSharedLoginDataStore("John", "123456");
			IDeviceInfoDataStore deviceInfoDataStore = new MockDeviceInfoDataStore("1234565");
			var itemDetailViewModel = new ItemDetailViewModel( collar,loginDataStore, deviceInfoDataStore);

			var maplink = itemDetailViewModel.GetMapUrl();
			Assert.Equal( "https://test.whereisfinder.com/Identity/Account/SilentLogin?Username=John&Language=en&ReturnUrl=%2FPet%2FMap%3Fusername%3DJohn%26collarnumber%3D1", maplink);
		}

		[Fact]
		public void GetMapUrlWPFTest()
		{
			var collar = new Collar { CollarNumber = 1, Name = "Peppa", IsConnected = true, IsGPSConnected = false, Battery = 100, Radio = 90 };
			ILoginDataStore loginDataStore = new MockSharedLoginDataStore("John", "123456");
			IDeviceInfoDataStore deviceInfoDataStore = new MockDeviceInfoDataStore("1234565");
			var itemDetailViewModel = new ItemDetailViewModel(collar, loginDataStore, deviceInfoDataStore);
//mock the global services null is in the list with WPF
			var maplink = itemDetailViewModel.GetMapUrl();
			Assert.Equal("https://test.whereisfinder.com/Identity/Account/SilentLogin?Username=John&Language=en&ReturnUrl=%2FPet%2FMap%3Fusername%3DJohn%26collarnumber%3D1", maplink);
		}

	}
}
