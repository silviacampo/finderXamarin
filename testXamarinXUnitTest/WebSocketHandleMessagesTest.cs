using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using testXamarin.Models;
using testXamarin.Services;
using testXamarinXUnitTest.Mock;
using Xamarin.Forms;
using Xunit;

namespace testXamarinXUnitTest
{
	public class WebSocketHandlerMessagesTest
	{
		public WebSocketHandlerMessagesTest()
		{
			MockForms.Init();
		}

		[Fact]
		public void DownloadFileTest()
		{
			ILoginDataStore loginDataStore = new MockSharedLoginDataStore("John", "123456");
			List<Base> MockItems = new List<Base>
			{
				new Base { BaseNumber = 1, Name="Bluegiga CR Demo", IsConnected= true, IsPlugged = true, IsCharging = true, Battery=80, HasBattery = true, Radio=50},
				new Base { BaseNumber = 2, Name="[TV] Samsung 7 Series (55) 2", IsConnected= false, IsPlugged = false, IsCharging = false, Battery=0, HasBattery = true, Radio=80},
				new Base { BaseNumber = 3, Name="test1", IsConnected= true, IsPlugged = true, IsCharging = false, Battery=0, HasBattery = false, Radio=50},
				new Base { BaseNumber = 4, Name="test2", IsConnected= true, IsPlugged = false, IsCharging = false, Battery=80, HasBattery = true, Radio=50},
				new Base { BaseNumber = 5, Name="test3", IsConnected= false, IsPlugged = true, IsCharging = true, Battery=80, HasBattery = true, Radio=50},
			};
			IDataStore<Base> baseDataStore = new MockBaseDataStore(MockItems);
			var mockCollars = new List<Collar>
			{
				new Collar { CollarNumber = 1, Name="Peppa", IsConnected= true, IsGPSConnected= false, Battery=100, Radio=90 },
				new Collar { CollarNumber = 2, Name="Hunter", IsConnected= false, IsGPSConnected = true,  Battery=50, Radio=20 },
				new Collar { CollarNumber = 3, Name="Peppa2", IsConnected= true, IsGPSConnected= true, Battery=80, Radio=9 },
				new Collar { CollarNumber = 4, Name="Peppa3", IsConnected= false, IsGPSConnected= false, Battery=20, Radio=90 },
			};
			IDataStore<Collar> collarDataStore = new MockCollarDataStore(mockCollars);
			IDeviceInfoDataStore deviceInfoDataStore = new MockDeviceInfoDataStore("19283746");
			IDownloadFileService downloadFileService = new MockDownloadFileService();
			IVibrationService vibrationService = new MockVibrationService();
			ILogManager logManager = new MockLogManager();
			var websocketService = new WebSocketService(loginDataStore,baseDataStore,collarDataStore, deviceInfoDataStore, downloadFileService, vibrationService, logManager);

			bool message = false;
			MessagingCenter.Subscribe<IWebSocketService, string>(this, MessagingCenterService.Items.DownloadFile.ToString(), (s, e) =>
			{
				message = true;
			});
			WSMessage wsm = new WSMessage()
			{
				UserId = "system",
				MessagDateTime = DateTime.Now,
				Type = WSMessageType.DownloadFile,
				Text = "[\"/device/download?type=7&filename=bundleconfig-3.json\",\"/device/download?type=6&filename=new 1.txt-1_2\",\"/device/download?type=4&filename=taco-2.json\",\"/device/download?type=3&filename=taco-3.json\",\"/device/download?type=2&filename=App.Release-10.config\",\"/device/download?type=5&filename=log4net.config\",\"/device/download?type=1&filename=mgaoffline-19_04_16.ubx\"]" };

			string msg = JsonConvert.SerializeObject(wsm);
			websocketService.HandleMessages(msg);
			Assert.True(message);
		}

		//[Fact]
		//public async Task OrderPropertyIsNotNullAfterViewModelInitializationTest()
		//{
		//var orderService = new OrderMockService();
		//var orderViewModel = new OrderDetailViewModel(orderService);

		//var order = await orderService.GetOrderAsync(1, GlobalSetting.Instance.AuthToken);
		//await orderViewModel.InitializeAsync(order);

		//Assert.NotNull(orderViewModel.Order);
		//}

		//[Fact]
		//public async Task SettingOrderPropertyShouldRaisePropertyChanged()
		//{
		//bool invoked = false;
		//var orderService = new OrderMockService();
		//var orderViewModel = new OrderDetailViewModel(orderService);

		//orderViewModel.PropertyChanged += (sender, e) =>
		//{
		//	if (e.PropertyName.Equals("Order"))
		//		invoked = true;
		//};
		//var order = await orderService.GetOrderAsync(1, GlobalSetting.Instance.AuthToken);
		//await orderViewModel.InitializeAsync(order);

		//	Assert.True(invoked);
		//}

		//[Fact]
		//public void AddCatalogItemCommandSendsAddProductMessageTest()
		//{
		//	bool messageReceived = false;
		//var catalogService = new CatalogMockService();
		//var catalogViewModel = new CatalogViewModel(catalogService);

		//Xamarin.Forms.MessagingCenter.Subscribe<CatalogViewModel, CatalogItem>(
		//	this, MessageKeys.AddProduct, (sender, arg) =>
		//	{
		//		messageReceived = true;
		//	});
		//catalogViewModel.AddCatalogItemCommand.Execute(null);

		//	Assert.True(messageReceived);
		//}

		//[Fact]
		//public void InvalidEventNameShouldThrowArgumentExceptionText()
		//{
		//var behavior = new MockEventToCommandBehavior
		//{
		//	EventName = "OnItemTapped"
		//};
		//var listView = new ListView();

		//Assert.Throws<ArgumentException>(() => listView.Behaviors.Add(behavior));
		//}

		//[Fact]
		//public void CheckValidationPassesWhenBothPropertiesHaveDataTest()
		//{
		//var mockViewModel = new MockViewModel();
		//mockViewModel.Forename.Value = "John";
		//mockViewModel.Surname.Value = "Smith";

		//bool isValid = mockViewModel.Validate();

		//Assert.True(isValid);
		//}

		//[Fact]
		//public void CheckValidationFailsWhenOnlyForenameHasDataTest()
		//{
		//var mockViewModel = new MockViewModel();
		//mockViewModel.Forename.Value = "John";

		//bool isValid = mockViewModel.Validate();

		//Assert.False(isValid);
		//Assert.NotNull(mockViewModel.Forename.Value);
		//Assert.Null(mockViewModel.Surname.Value);
		//Assert.True(mockViewModel.Forename.IsValid);
		//Assert.False(mockViewModel.Surname.IsValid);
		//Assert.Empty(mockViewModel.Forename.Errors);
		//Assert.NotEmpty(mockViewModel.Surname.Errors);
		//}

		/*
		 12/11/2018 9:15:34 AM	Message from broadcastAll	{"m":"[\"/device/download?type=6&filename=new 1.txt-1_2\"]","d":1544555734,"u":"system","t":16}
12/11/2018 9:14:28 AM	Last Files	{"m":"[\"/device/download?type=6&filename=baseConfig.xml\",\"/device/download?type=7&filename=log4net-6.config\",\"/device/download?type=5&filename=log4net.config\",\"/device/download?type=1&filename=mgaoffline-18_11_22.ubx\"]","d":1544555668,"u":"system","t":16}
		 */
	}
}
