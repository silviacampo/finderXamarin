using System;
using System.Collections.Generic;
using System.Text;
using testXamarin.Models;
using testXamarin.Services;
using testXamarin.ViewModels;
using Xunit;

namespace testXamarinXUnitTest
{
    public class ItemDetailUnitTest
    {

		[Fact]
		public void GetMapUrlTest()
		{
			var collar = new Collar { CollarNumber = 1, Name="Peppa", IsConnected= true, IsGPSConnected= false, Battery=100, Radio=90 };
			ILoginDataStore loginDataStore = new MockSharedLoginDataStore("John", "123456");
			IDeviceInfoDataStore deviceInfoDataStore = new MockDeviceInfoDataStore("1234565");
			var itemDetailViewModel = new ItemDetailViewModel( collar,loginDataStore, deviceInfoDataStore);

			var maplink = itemDetailViewModel.GetMapUrl();
			var linkroot = GlobalService.mapURL;
			Assert.Equal( linkroot + "?username=John&password=123456&collarnumber=1", maplink);
		}


	}
}
