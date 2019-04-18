using System;
using System.Collections.Generic;
using System.Linq;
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
		IDataStore<Base> baseDataStore;
		IDataStore<Collar> collarDataStore;
		IDeviceInfoDataStore deviceInfoDataStore;
		ILoginDataStore loginDataStore;

		private WebSocketService CreateWebSocketService() {
			loginDataStore = new MockSharedLoginDataStore("John", "123456");
			List<Base> MockItems = new List<Base>
			{
				new Base { BaseNumber = 1, Name="Bluegiga CR Demo", IsConnected= true, IsPlugged = true, IsCharging = true, Battery=80, HasBattery = true, Radio=50},
				new Base { BaseNumber = 2, Name="[TV] Samsung 7 Series (55) 2", IsConnected= false, IsPlugged = false, IsCharging = false, Battery=0, HasBattery = true, Radio=80},
				new Base { BaseNumber = 3, Name="test1", IsConnected= true, IsPlugged = true, IsCharging = false, Battery=0, HasBattery = false, Radio=50},
				new Base { BaseNumber = 4, Name="test2", IsConnected= true, IsPlugged = false, IsCharging = false, Battery=80, HasBattery = true, Radio=50},
				new Base { BaseNumber = 5, Name="test3", IsConnected= false, IsPlugged = true, IsCharging = true, Battery=80, HasBattery = true, Radio=50},
			};
			baseDataStore = new MockBaseDataStore(MockItems);
			var mockCollars = new List<Collar>
			{
				new Collar { CollarNumber = 1, Name="Peppa", IsConnected= true, IsGPSConnected= false, Battery=100, Radio=90 },
				new Collar { CollarNumber = 2, Name="Hunter", IsConnected= false, IsGPSConnected = true,  Battery=50, Radio=20 },
				new Collar { CollarNumber = 3, Name="Peppa2", IsConnected= true, IsGPSConnected= true, Battery=80, Radio=9 },
				new Collar { CollarNumber = 4, Name="Peppa3", IsConnected= false, IsGPSConnected= false, Battery=20, Radio=90 },
			};
			collarDataStore = new MockCollarDataStore(mockCollars);
			deviceInfoDataStore = new MockDeviceInfoDataStore("19283746");
			IDownloadFileService downloadFileService = new MockDownloadFileService();
			IVibrationService vibrationService = new MockVibrationService();
			ILogManager logManager = new MockLogManager();
			var websocketService = new WebSocketService(loginDataStore, baseDataStore, collarDataStore, deviceInfoDataStore, downloadFileService, vibrationService, logManager);
			return websocketService;
		}

		[Fact]
		public void LoginTest() {
			var websocketService = CreateWebSocketService();

			WSMessage wsm = new WSMessage()
			{
				UserId = "system",
				MessagDateTime = DateTime.Now,
				Type = WSMessageType.Login,
				Text = string.Empty
			};

			string msg = JsonConvert.SerializeObject(wsm);
			websocketService.HandleMessages(msg);
			//Todo test sending something
			Assert.True(true);
		}

		[Fact]
		public void BasesTest() {
			var websocketService = CreateWebSocketService();

			bool message = false;
			List<Base> newBases = new List<Base>();
			MessagingCenter.Subscribe<IWebSocketService, List<Base>>(this, MessagingCenterService.Items.StoreBases.ToString(), (s, e) =>
			{
				message = true;
				newBases = e;
			});

			var receivedBases = new List<Base>
			{
				new Base { BaseNumber = 1, Name="Base 1", IsConnected= true, IsPlugged = true, IsCharging = true, Battery=80, HasBattery = true, Radio=50},
				new Base { BaseNumber = 2, Name="Base 2", IsConnected= false, IsPlugged = false, IsCharging = false, Battery=0, HasBattery = true, Radio=80},
			};
			WSMessage wsm = new WSMessage()
			{
				UserId = "system",
				MessagDateTime = DateTime.Now,
				Type = WSMessageType.Bases,
				Text = JsonConvert.SerializeObject(receivedBases)
			};

			string msg = JsonConvert.SerializeObject(wsm);
			websocketService.HandleMessages(msg);

			List<Base> savedBases = ((MockBaseDataStore)baseDataStore).items;

			Assert.Equal(receivedBases.Count, savedBases.Count);
			Assert.Equal(receivedBases[0].Name, savedBases[0].Name);
			Assert.Equal(receivedBases[1].Name, savedBases[1].Name);
			Assert.True(message);
			Assert.Equal(receivedBases.Count, newBases.Count);
			Assert.Equal(receivedBases[0].Name, newBases[0].Name);
			Assert.Equal(receivedBases[1].Name, newBases[1].Name);
		}

		[Fact]
		public void BaseTest() {
			var websocketService = CreateWebSocketService();

			bool message = false;
			Base newBase = new Base();
			MessagingCenter.Subscribe<IWebSocketService, Base>(this, MessagingCenterService.Items.NewBase.ToString(), (s, e) =>
			{
				message = true;
				newBase = e;
			});

			var receivedBase = new Base { BaseNumber = 1, Name="Base 1", IsConnected= true, IsPlugged = true, IsCharging = true, Battery=80, HasBattery = true, Radio=50};

			WSMessage wsm = new WSMessage()
			{
				UserId = "system",
				MessagDateTime = DateTime.Now,
				Type = WSMessageType.Base,
				Text = JsonConvert.SerializeObject(receivedBase)
			};

			string msg = JsonConvert.SerializeObject(wsm);
			websocketService.HandleMessages(msg);

			List<Base> savedBases = ((MockBaseDataStore)baseDataStore).items;

			Assert.Equal(6, savedBases.Count);
			Assert.True(savedBases.Exists(b=>b.Name == receivedBase.Name));

			Assert.True(message);
			Assert.Equal(receivedBase.Name, newBase.Name);
		}

		[Fact]
		public void BaseCoreTest() {
			var websocketService = CreateWebSocketService();

			bool message = false;
			BaseCore newBase = new BaseCore();
			MessagingCenter.Subscribe<IWebSocketService, BaseCore>(this, MessagingCenterService.Items.UpdateBaseCore.ToString(), (s, e) =>
			{
				message = true;
				newBase = e;
			});

			var receivedBase = new BaseCore { BaseNumber = 1, Name = "Base new name 1"};

			WSMessage wsm = new WSMessage()
			{
				UserId = "system",
				MessagDateTime = DateTime.Now,
				Type = WSMessageType.BaseCore,
				Text = JsonConvert.SerializeObject(receivedBase)
			};

			string msg = JsonConvert.SerializeObject(wsm);
			websocketService.HandleMessages(msg);

			List<Base> savedBases = ((MockBaseDataStore)baseDataStore).items;

			Assert.Equal(5, savedBases.Count);
			Assert.True(savedBases.Exists(b => b.Name == receivedBase.Name));

			Assert.True(message);
			Assert.Equal(receivedBase.Name, newBase.Name);
		}

		[Fact]
		public void BaseStatusTest() {
			var websocketService = CreateWebSocketService();

			bool message = false;
			BaseStatus newBase = new BaseStatus();
			MessagingCenter.Subscribe<IWebSocketService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), (s, e) =>
			{
				message = true;
				newBase = e;
			});

			var receivedBase = new BaseStatus { BaseNumber = 1, IsConnected = true, IsPlugged = true, IsCharging = true, Battery = 80, HasBattery = true, Radio = 50 }; ;

			WSMessage wsm = new WSMessage()
			{
				UserId = "system",
				MessagDateTime = DateTime.Now,
				Type = WSMessageType.BaseStatus,
				Text = JsonConvert.SerializeObject(receivedBase)
			};

			string msg = JsonConvert.SerializeObject(wsm);
			websocketService.HandleMessages(msg);

			List<Base> savedBases = ((MockBaseDataStore)baseDataStore).items;

			Assert.Equal(5, savedBases.Count);
			Assert.True(savedBases.Exists(b => b.IsConnected == true && b.IsPlugged == true && b.Battery == 80));

			Assert.True(message);
			Assert.Equal(receivedBase.IsConnected, newBase.IsConnected);
			Assert.Equal(receivedBase.IsPlugged, newBase.IsPlugged);
			//Assert.Equal(receivedBase.IsCharging, newBase.IsCharging);
			Assert.Equal(receivedBase.Battery, newBase.Battery);
			//Assert.Equal(receivedBase.HasBattery, newBase.HasBattery);
			//Assert.Equal(receivedBase.Radio, newBase.Radio);
		}

		[Fact]
		public void DeletedBaseTest() {
			var websocketService = CreateWebSocketService();

			bool message = false;
			int removedBase;
			MessagingCenter.Subscribe<IWebSocketService, int>(this, MessagingCenterService.Items.RemoveBase.ToString(), (s, e) =>
			{
				message = true;
				removedBase = e;
			});

			int receivedBase = 1;

			WSMessage wsm = new WSMessage()
			{
				UserId = "system",
				MessagDateTime = DateTime.Now,
				Type = WSMessageType.DeletedBase,
				Text = receivedBase.ToString()
			};

			string msg = JsonConvert.SerializeObject(wsm);
			websocketService.HandleMessages(msg);

			List<Base> savedBases = ((MockBaseDataStore)baseDataStore).items;

			Assert.Equal(4, savedBases.Count);
			Assert.False(savedBases.Exists(b => b.BaseNumber == receivedBase));

			Assert.True(message);
		}

		[Fact]
		public void CollarsTest() {
			var websocketService = CreateWebSocketService();

			bool message = false;
			List<Collar> newCollars = new List<Collar>();
			MessagingCenter.Subscribe<IWebSocketService, List<Collar>>(this, MessagingCenterService.Items.StoreCollars.ToString(), (s, e) =>
			{
				message = true;
				newCollars = e;
			});

			var receivedCollars = new List<Collar>
			{
				new Collar { CollarNumber = 1, Name="Collar 1", IsConnected= true, IsGPSConnected= false, Battery=100, Radio=90 },
				new Collar { CollarNumber = 2, Name="Collar 2", IsConnected= false, IsGPSConnected = true,  Battery=50, Radio=20 },
			};
			WSMessage wsm = new WSMessage()
			{
				UserId = "system",
				MessagDateTime = DateTime.Now,
				Type = WSMessageType.Collars,
				Text = JsonConvert.SerializeObject(receivedCollars)
			};

			string msg = JsonConvert.SerializeObject(wsm);
			websocketService.HandleMessages(msg);

			List<Collar> savedCollars = ((MockCollarDataStore)collarDataStore).collars;

			Assert.Equal(receivedCollars.Count, savedCollars.Count);
			Assert.Equal(receivedCollars[0].Name, savedCollars[0].Name);
			Assert.Equal(receivedCollars[1].Name, savedCollars[1].Name);
			Assert.True(message);
			Assert.Equal(receivedCollars.Count, newCollars.Count);
			Assert.Equal(receivedCollars[0].Name, newCollars[0].Name);
			Assert.Equal(receivedCollars[1].Name, newCollars[1].Name);
		}
		[Fact]
		public void CollarTest() {
			var websocketService = CreateWebSocketService();

			bool message = false;
			Collar newCollar = new Collar();
			MessagingCenter.Subscribe<IWebSocketService, Collar>(this, MessagingCenterService.Items.NewCollar.ToString(), (s, e) =>
			{
				message = true;
				newCollar = e;
			});

			var receivedCollar = new Collar { CollarNumber = 1, Name = "new Collar 1", IsConnected = true, IsGPSConnected = false, Battery = 100, Radio = 90 };

			WSMessage wsm = new WSMessage()
			{
				UserId = "system",
				MessagDateTime = DateTime.Now,
				Type = WSMessageType.Collar,
				Text = JsonConvert.SerializeObject(receivedCollar)
			};

			string msg = JsonConvert.SerializeObject(wsm);
			websocketService.HandleMessages(msg);

			List<Collar> savedCollars = ((MockCollarDataStore)collarDataStore).collars;

			Assert.Equal(5, savedCollars.Count);
			Assert.True(savedCollars.Exists(b => b.Name == receivedCollar.Name));

			Assert.True(message);
			Assert.Equal(receivedCollar.Name, newCollar.Name);
		}
		[Fact]
		public void CollarCoreTest() {
			var websocketService = CreateWebSocketService();

			bool message = false;
			CollarCore newCollar = new CollarCore();
			MessagingCenter.Subscribe<IWebSocketService, CollarCore>(this, MessagingCenterService.Items.UpdateCollarCore.ToString(), (s, e) =>
			{
				message = true;
				newCollar = e;
			});

			var receivedCollar = new CollarCore { CollarNumber = 1, Name = "Collar new name 1" };

			WSMessage wsm = new WSMessage()
			{
				UserId = "system",
				MessagDateTime = DateTime.Now,
				Type = WSMessageType.CollarCore,
				Text = JsonConvert.SerializeObject(receivedCollar)
			};

			string msg = JsonConvert.SerializeObject(wsm);
			websocketService.HandleMessages(msg);

			List<Collar> savedCollars = ((MockCollarDataStore)collarDataStore).collars;

			Assert.Equal(4, savedCollars.Count);
			Assert.True(savedCollars.Exists(b => b.Name == receivedCollar.Name));

			Assert.True(message);
			Assert.Equal(receivedCollar.Name, newCollar.Name);
		}
		[Fact]
		public void CollarStatusTest() {
			var websocketService = CreateWebSocketService();

			bool message = false;
			CollarStatus newCollar = new CollarStatus();
			MessagingCenter.Subscribe<IWebSocketService, CollarStatus>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString(), (s, e) =>
			{
				message = true;
				newCollar = e;
			});

			var receivedCollar = new CollarStatus { CollarNumber = 1, BaseNumber = 1, IsConnected = true, IsGPSConnected = true, Battery = 80,  Radio = 50 }; ;

			WSMessage wsm = new WSMessage()
			{
				UserId = "system",
				MessagDateTime = DateTime.Now,
				Type = WSMessageType.CollarStatus,
				Text = JsonConvert.SerializeObject(receivedCollar)
			};

			string msg = JsonConvert.SerializeObject(wsm);
			websocketService.HandleMessages(msg);

			List<Collar> savedCollars = ((MockCollarDataStore)collarDataStore).collars;

			Assert.Equal(4, savedCollars.Count);
			Assert.True(savedCollars.Exists(b => b.IsConnected == true && b.IsGPSConnected == true && b.Battery == 80));

			Assert.True(message);
			Assert.Equal(receivedCollar.IsConnected, newCollar.IsConnected);
			Assert.Equal(receivedCollar.IsGPSConnected, newCollar.IsGPSConnected);
			Assert.Equal(receivedCollar.Battery, newCollar.Battery);
		}
		[Fact]
		public void DeletedCollarTest() {
			var websocketService = CreateWebSocketService();

			bool message = false;
			int removedCollar;
			MessagingCenter.Subscribe<IWebSocketService, int>(this, MessagingCenterService.Items.RemoveCollar.ToString(), (s, e) =>
			{
				message = true;
				removedCollar = e;
			});

			int receivedCollar = 1;

			WSMessage wsm = new WSMessage()
			{
				UserId = "system",
				MessagDateTime = DateTime.Now,
				Type = WSMessageType.DeletedCollar,
				Text = receivedCollar.ToString()
			};

			string msg = JsonConvert.SerializeObject(wsm);
			websocketService.HandleMessages(msg);

			List<Collar> savedCollars = ((MockCollarDataStore)collarDataStore).collars;

			Assert.Equal(3, savedCollars.Count);
			Assert.False(savedCollars.Exists(b => b.BaseNumber == receivedCollar));

			Assert.True(message);
		}

		[Fact]
		public void DeviceInfoTest() {
			var websocketService = CreateWebSocketService();

			string receivedGuid = "123456";

			WSMessage wsm = new WSMessage()
			{
				UserId = "system",
				MessagDateTime = DateTime.Now,
				Type = WSMessageType.DeviceInfo,
				Text = receivedGuid
			};

			string msg = JsonConvert.SerializeObject(wsm);
			websocketService.HandleMessages(msg);

			string savedGuid = ((MockDeviceInfoDataStore)deviceInfoDataStore).GetId();

			Assert.Equal(receivedGuid, savedGuid);

		}
		[Fact]
		public void DeviceBannedTrueTest() {
			var websocketService = CreateWebSocketService();

			bool message = false;
			MessagingCenter.Subscribe<IWebSocketService, bool>(this, MessagingCenterService.Items.DeviceBanned.ToString(), (s, e) =>
			{
				message = true;
			});

			WSMessage wsm = new WSMessage()
			{
				UserId = "system",
				MessagDateTime = DateTime.Now,
				Type = WSMessageType.DeviceBanned,
				Text = true.ToString()
			};

			string msg = JsonConvert.SerializeObject(wsm);
			websocketService.HandleMessages(msg);

			User savedUser = ((MockSharedLoginDataStore)loginDataStore).GetCredentials();
			List<Base> savedBases = ((MockBaseDataStore)baseDataStore).items;
			List<Collar> savedCollars = ((MockCollarDataStore)collarDataStore).collars;

			Assert.Null(savedUser);
			Assert.Null(savedBases);
			Assert.Null(savedCollars);
			Assert.True(message);
		}
		[Fact]
		public void DeviceBannedFalseTest()
		{
			var websocketService = CreateWebSocketService();

			bool message = false;
			MessagingCenter.Subscribe<IWebSocketService, bool>(this, MessagingCenterService.Items.DeviceBanned.ToString(), (s, e) =>
			{
				message = true;
			});

			WSMessage wsm = new WSMessage()
			{
				UserId = "system",
				MessagDateTime = DateTime.Now,
				Type = WSMessageType.DeviceBanned,
				Text = false.ToString()
			};

			string msg = JsonConvert.SerializeObject(wsm);
			websocketService.HandleMessages(msg);

			User savedUser = ((MockSharedLoginDataStore)loginDataStore).GetCredentials();
			List<Base> savedBases = ((MockBaseDataStore)baseDataStore).items;
			List<Collar> savedCollars = ((MockCollarDataStore)collarDataStore).collars;

			Assert.NotNull(savedUser);
			Assert.NotNull(savedBases);
			Assert.NotNull(savedCollars);
			Assert.False(message);
		}

		[Fact]
		public void MissingSubscriptionTest() {
			var websocketService = CreateWebSocketService();

			bool message = false;
			bool missing = false;
			MessagingCenter.Subscribe<IWebSocketService, bool>(this, MessagingCenterService.Items.MissingSubscription.ToString(), (s, e) =>
			{
				message = true;
				missing = e;
			});

			WSMessage wsm = new WSMessage()
			{
				UserId = "system",
				MessagDateTime = DateTime.Now,
				Type = WSMessageType.MissingSubscription,
				Text = true.ToString()
			};

			string msg = JsonConvert.SerializeObject(wsm);
			websocketService.HandleMessages(msg);

			User savedUser = ((MockSharedLoginDataStore)loginDataStore).GetCredentials();

			Assert.True(savedUser.MissingSubscription);
			Assert.True(missing);
			Assert.True(message);
		}
		[Fact]
		public void SwitchModeTest() {
			var websocketService = CreateWebSocketService();

			bool message = false;
			ConfigMode newConfig = new ConfigMode();
			MessagingCenter.Subscribe<IWebSocketService, ConfigMode>(this, MessagingCenterService.Items.SwitchMode.ToString(), (s, e) =>
			{
				message = true;
				newConfig = e;
			});

			ConfigMode receivedConfig = new ConfigMode() { CollarNumber = 1, Config = new byte[20], Type = ConfigModeTypes.Emergency };

			WSMessage wsm = new WSMessage()
			{
				UserId = "system",
				MessagDateTime = DateTime.Now,
				Type = WSMessageType.SwitchMode,
				Text = JsonConvert.SerializeObject(receivedConfig)
			};

			string msg = JsonConvert.SerializeObject(wsm);
			websocketService.HandleMessages(msg);

			List<Collar> savedCollars = ((MockCollarDataStore)collarDataStore).collars;

			Assert.True(savedCollars.FirstOrDefault(c => c.CollarNumber == receivedConfig.CollarNumber).IsLost);
			Assert.Equal(receivedConfig.CollarNumber, newConfig.CollarNumber);
			Assert.Equal(receivedConfig.Type, newConfig.Type);
			Assert.True(message);
		}

		[Fact]
		public void DownloadFileTest()
		{
			var websocketService = CreateWebSocketService();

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
	}
}
