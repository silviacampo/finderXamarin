using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using testXamarin.Models;
using testXamarin.Services;
using testXamarin.ViewModels;
using testXamarinXUnitTest.Mock;
using Xamarin.Forms;
using Xunit;

namespace testXamarinXUnitTest
{
    public class ItemsUnitTest
    {
		public ItemsUnitTest()
		{
			MockForms.Init();
		}

		//[Fact]
		//public void Test1()
		//{

		//}

		[Fact]
		public void LoadItemsCommandItemsViewModelInitTest()
		{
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
			IDataStore< Collar > collarDataStore = new MockCollarDataStore(mockCollars);
			ILoginDataStore loginDataStore = new MockSharedLoginDataStore("John", "123456");
			IVibrationService vibrationService = new MockVibrationService();
			IWebSocketService wsService = new MockWebSocketService(loginDataStore);
			IBLEService bleService = new MockBLEService();
			IUSBService usbService = new MockUSBService();
			ILoginService loginService = new MockLoginService();
			ILogManager logManager = new MockLogManager();
			var itemsViewModel = new ItemsViewModel(baseDataStore, collarDataStore, loginDataStore, wsService, bleService, loginService, vibrationService, usbService, logManager);
			itemsViewModel.LoadItemsCommand.Execute(null);

			Assert.True(itemsViewModel.Bases.Count == 5);
			Assert.True(itemsViewModel.Collars.Count == 4);
		}

		[Fact]
		public void LoadItemsCommandEmptyItemsViewModelInitTest()
		{
			List<Base> MockItems = new List<Base>();
			IDataStore<Base> baseDataStore = new MockBaseDataStore(MockItems);
			var mockCollars = new List<Collar>();
			IDataStore<Collar> collarDataStore = new MockCollarDataStore(mockCollars);
			ILoginDataStore loginDataStore = new MockSharedLoginDataStore("John", "123456");
			IVibrationService vibrationService = new MockVibrationService();
			IWebSocketService wsService = new MockWebSocketService(loginDataStore);
			IBLEService bleService = new MockBLEService();
			IUSBService usbService = new MockUSBService();
			ILoginService loginService = new MockLoginService();
			ILogManager logManager = new MockLogManager();
			var itemsViewModel = new ItemsViewModel(baseDataStore, collarDataStore, loginDataStore, wsService, bleService, loginService, vibrationService, usbService, logManager);
			itemsViewModel.LoadItemsCommand.Execute(null);

			Assert.True(itemsViewModel.Bases.Count == 0);
			Assert.True(itemsViewModel.Collars.Count == 0);
		}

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

		[Fact]
		public void ReceiveBasesMessageFromWebSocketItemsViewModelTest()
		{
			List<Base> MockItems = new List<Base>();
			IDataStore<Base> baseDataStore = new MockBaseDataStore(MockItems);
			var mockCollars = new List<Collar>();
			IDataStore<Collar> collarDataStore = new MockCollarDataStore(mockCollars);
			ILoginDataStore loginDataStore = new MockSharedLoginDataStore("John", "123456");
			IVibrationService vibrationService = new MockVibrationService();
			IWebSocketService wsService = new MockWebSocketService(loginDataStore);
			IBLEService bleService = new MockBLEService();
			IUSBService usbService = new MockUSBService();
			ILoginService loginService = new MockLoginService();
			ILogManager logManager = new MockLogManager();
			var itemsViewModel = new ItemsViewModel(baseDataStore, collarDataStore, loginDataStore, wsService, bleService, loginService, vibrationService, usbService, logManager);

			IWebSocketService webSocket = new MockWebSocketService(new MockSharedLoginDataStore("John", "123456"));
			bool message = false;
			MessagingCenter.Subscribe<IWebSocketService, List<Base>>(this, MessagingCenterService.Items.StoreBases.ToString(), (s, e) =>
			{
				message = true;
			});
			List<Base> mockItems = new List<Base>
			{
				new Base { BaseNumber = 3, Name="test1", IsConnected= true, IsPlugged = true, IsCharging = false, Battery=0, HasBattery = false, Radio=50},
			};
			((MockWebSocketService)webSocket).SendBases(mockItems);
			Assert.True(message);
			Assert.True(itemsViewModel.Bases.Count == 1);
		}

		[Fact]
		public void ReceiveBaseMessageFromWebSocketItemsViewModelTest()
		{
			List<Base> MockItems = new List<Base>();
			IDataStore<Base> baseDataStore = new MockBaseDataStore(MockItems);
			var mockCollars = new List<Collar>();
			IDataStore<Collar> collarDataStore = new MockCollarDataStore(mockCollars);
			ILoginDataStore loginDataStore = new MockSharedLoginDataStore("John", "123456");
			IVibrationService vibrationService = new MockVibrationService();
			IWebSocketService wsService = new MockWebSocketService(loginDataStore);
			IBLEService bleService = new MockBLEService();
			IUSBService usbService = new MockUSBService();
			ILoginService loginService = new MockLoginService();
			ILogManager logManager = new MockLogManager();
			var itemsViewModel = new ItemsViewModel(baseDataStore, collarDataStore, loginDataStore, wsService, bleService, loginService, vibrationService, usbService, logManager);

			IWebSocketService webSocket = new MockWebSocketService(new MockSharedLoginDataStore("John", "123456"));
			bool message = false;
			MessagingCenter.Subscribe<IWebSocketService, Base>(this, MessagingCenterService.Items.NewBase.ToString(), (s, e) =>
			{
				message = true;
			});
			Base mockItem = new Base() { BaseNumber = 3, Name="test1", IsConnected= true, IsPlugged = true, IsCharging = false, Battery=0, HasBattery = false, Radio=50};
			((MockWebSocketService)webSocket).SendBase(mockItem);
			Assert.True(message);
			Assert.True(itemsViewModel.Bases.Count == 1);
		}

		[Fact]
		public void ReceiveBaseCoreMessageFromWebSocketItemsViewModelTest()
		{
			List<Base> MockItems = new List<Base>
			{
				new Base { BaseNumber = 3, Name="test1", IsConnected= true, IsPlugged = true, IsCharging = false, Battery=0, HasBattery = false, Radio=50},
			};
			IDataStore<Base> baseDataStore = new MockBaseDataStore(MockItems);
			var mockCollars = new List<Collar>();
			IDataStore<Collar> collarDataStore = new MockCollarDataStore(mockCollars);
			ILoginDataStore loginDataStore = new MockSharedLoginDataStore("John", "123456");
			IVibrationService vibrationService = new MockVibrationService();
			IWebSocketService wsService = new MockWebSocketService(loginDataStore);
			IBLEService bleService = new MockBLEService();
			IUSBService usbService = new MockUSBService();
			ILoginService loginService = new MockLoginService();
			ILogManager logManager = new MockLogManager();
			var itemsViewModel = new ItemsViewModel(baseDataStore, collarDataStore, loginDataStore, wsService, bleService, loginService, vibrationService, usbService, logManager);
			itemsViewModel.LoadItemsCommand.Execute(null);
			IWebSocketService webSocket = new MockWebSocketService(new MockSharedLoginDataStore("John", "123456"));
			bool message = false;
			MessagingCenter.Subscribe<IWebSocketService, BaseCore>(this, MessagingCenterService.Items.UpdateBaseCore.ToString(), (s, e) =>
			{
				message = true;
			});
			BaseCore mockItem = new BaseCore() { BaseNumber = 3, Name="test1Modified" };
			((MockWebSocketService)webSocket).SendBaseCore(mockItem);
			Assert.True(message);
			Assert.True(itemsViewModel.Bases[0].Name == "test1Modified");
		}

		[Fact]
		public void ReceiveBaseStatusMessageFromWebSocketItemsViewModelTest()
		{
			List<Base> MockItems = new List<Base>
			{
				new Base { BaseNumber = 3, Name="test1", IsConnected= true, IsPlugged = true, IsCharging = false, Battery=0, HasBattery = false, Radio=50},
			};
			IDataStore<Base> baseDataStore = new MockBaseDataStore(MockItems);
			var mockCollars = new List<Collar>();
			IDataStore<Collar> collarDataStore = new MockCollarDataStore(mockCollars);
			ILoginDataStore loginDataStore = new MockSharedLoginDataStore("John", "123456");
			IVibrationService vibrationService = new MockVibrationService();
			IWebSocketService wsService = new MockWebSocketService(loginDataStore);
			IBLEService bleService = new MockBLEService();
			IUSBService usbService = new MockUSBService();
			ILoginService loginService = new MockLoginService();
			ILogManager logManager = new MockLogManager();
			var itemsViewModel = new ItemsViewModel(baseDataStore, collarDataStore, loginDataStore, wsService, bleService, loginService, vibrationService, usbService, logManager);
			itemsViewModel.LoadItemsCommand.Execute(null);
			IWebSocketService webSocket = new MockWebSocketService(new MockSharedLoginDataStore("John", "123456"));
			bool message = false;
			MessagingCenter.Subscribe<IWebSocketService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), (s, e) =>
			{
				message = true;
			});
			BaseStatus mockItem = new BaseStatus() { BaseNumber = 3, IsConnected = false, ConnectedTo="Me", IsPlugged = false, IsCharging = true, Battery = 50, HasBattery = true, Radio = 100 };
			((MockWebSocketService)webSocket).SendBaseStatus(mockItem);
			Assert.True(message);
			Assert.True(itemsViewModel.Bases[0].IsConnected == false);
		}

		[Fact]
		public void ReceiveCollarsMessageFromWebSocketItemsViewModelTest()
		{
			List<Base> MockItems = new List<Base>();
			IDataStore<Base> baseDataStore = new MockBaseDataStore(MockItems);
			var mockCollars = new List<Collar>();
			IDataStore<Collar> collarDataStore = new MockCollarDataStore(mockCollars);
			ILoginDataStore loginDataStore = new MockSharedLoginDataStore("John", "123456");
			IVibrationService vibrationService = new MockVibrationService();
			IWebSocketService wsService = new MockWebSocketService(loginDataStore);
			IBLEService bleService = new MockBLEService();
			IUSBService usbService = new MockUSBService();
			ILoginService loginService = new MockLoginService();
			ILogManager logManager = new MockLogManager();
			var itemsViewModel = new ItemsViewModel(baseDataStore, collarDataStore, loginDataStore, wsService, bleService, loginService, vibrationService, usbService, logManager);

			IWebSocketService webSocket = new MockWebSocketService(new MockSharedLoginDataStore("John", "123456"));
			bool message = false;
			MessagingCenter.Subscribe<IWebSocketService, List<Collar>>(this, MessagingCenterService.Items.StoreCollars.ToString(), (s, e) =>
			{
				message = true;
			});
			List<Collar> mockItems = new List<Collar>
			{
				new Collar { CollarNumber = 1, Name="Peppa", IsConnected= true, IsGPSConnected= false, Battery=100, Radio=90 }
			};
			((MockWebSocketService)webSocket).SendCollars(mockItems);
			Assert.True(message);
			Assert.True(itemsViewModel.Collars.Count == 1);
		}

		[Fact]
		public void ReceiveCollarMessageFromWebSocketItemsViewModelTest()
		{
			List<Base> MockItems = new List<Base>();
			IDataStore<Base> baseDataStore = new MockBaseDataStore(MockItems);
			var mockCollars = new List<Collar>();
			IDataStore<Collar> collarDataStore = new MockCollarDataStore(mockCollars);
			ILoginDataStore loginDataStore = new MockSharedLoginDataStore("John", "123456");
			IVibrationService vibrationService = new MockVibrationService();
			IWebSocketService wsService = new MockWebSocketService(loginDataStore);
			IBLEService bleService = new MockBLEService();
			IUSBService usbService = new MockUSBService();
			ILoginService loginService = new MockLoginService();
			ILogManager logManager = new MockLogManager();
			var itemsViewModel = new ItemsViewModel(baseDataStore, collarDataStore, loginDataStore, wsService, bleService, loginService, vibrationService, usbService, logManager);

			IWebSocketService webSocket = new MockWebSocketService(new MockSharedLoginDataStore("John", "123456"));
			bool message = false;
			MessagingCenter.Subscribe<IWebSocketService, Collar>(this, MessagingCenterService.Items.NewCollar.ToString(), (s, e) =>
			{
				message = true;
			});
			Collar mockItem = new Collar { CollarNumber = 1, Name = "Peppa", IsConnected = true, IsGPSConnected = false, Battery = 100, Radio = 90 };
			((MockWebSocketService)webSocket).SendCollar(mockItem);
			Assert.True(message);
			Assert.True(itemsViewModel.Collars.Count == 1);
		}

		[Fact]
		public void ReceiveCollarCoreMessageFromWebSocketItemsViewModelTest()
		{
			List<Base> MockItems = new List<Base>
			{
				new Base { BaseNumber = 3, Name="test1", IsConnected= true, IsPlugged = true, IsCharging = false, Battery=0, HasBattery = false, Radio=50},
			};
			IDataStore<Base> baseDataStore = new MockBaseDataStore(MockItems);
			var mockCollars = new List<Collar>
			{
				new Collar { CollarNumber = 1, Name="Peppa", IsConnected= true, IsGPSConnected= false, Battery=100, Radio=90 }
			};
			IDataStore<Collar> collarDataStore = new MockCollarDataStore(mockCollars);
			ILoginDataStore loginDataStore = new MockSharedLoginDataStore("John", "123456");
			IVibrationService vibrationService = new MockVibrationService();
			IWebSocketService wsService = new MockWebSocketService(loginDataStore);
			IBLEService bleService = new MockBLEService();
			IUSBService usbService = new MockUSBService();
			ILoginService loginService = new MockLoginService();
			ILogManager logManager = new MockLogManager();
			var itemsViewModel = new ItemsViewModel(baseDataStore, collarDataStore, loginDataStore, wsService, bleService, loginService, vibrationService, usbService, logManager);
			itemsViewModel.LoadItemsCommand.Execute(null);
			IWebSocketService webSocket = new MockWebSocketService(new MockSharedLoginDataStore("John", "123456"));
			bool message = false;
			MessagingCenter.Subscribe<IWebSocketService, CollarCore>(this, MessagingCenterService.Items.UpdateCollarCore.ToString(), (s, e) =>
			{
				message = true;
			});
			CollarCore mockItem = new CollarCore() { CollarNumber = 1, Name = "PeppaModified" };
			((MockWebSocketService)webSocket).SendCollarCore(mockItem);
			Assert.True(message);
			Assert.True(itemsViewModel.Collars[0].Name == "PeppaModified");
		}

		[Fact]
		public void ReceiveCollarStatusMessageFromWebSocketItemsViewModelTest()
		{
			List<Base> MockItems = new List<Base>
			{
				new Base { BaseNumber = 3, Name="test1", IsConnected= true, IsPlugged = true, IsCharging = false, Battery=0, HasBattery = false, Radio=50},
			};
			IDataStore<Base> baseDataStore = new MockBaseDataStore(MockItems);
			var mockCollars = new List<Collar>
			{
				new Collar { CollarNumber = 1, Name="Peppa", IsConnected= true, IsGPSConnected= false, Battery=100, Radio=90 }
			};
			IDataStore<Collar> collarDataStore = new MockCollarDataStore(mockCollars);
			ILoginDataStore loginDataStore = new MockSharedLoginDataStore("John", "123456");
			IVibrationService vibrationService = new MockVibrationService();
			IWebSocketService wsService = new MockWebSocketService(loginDataStore);
			IBLEService bleService = new MockBLEService();
			IUSBService usbService = new MockUSBService();
			ILoginService loginService = new MockLoginService();
			ILogManager logManager = new MockLogManager();
			var itemsViewModel = new ItemsViewModel(baseDataStore, collarDataStore, loginDataStore, wsService, bleService, loginService, vibrationService, usbService, logManager);
			itemsViewModel.LoadItemsCommand.Execute(null);
			IWebSocketService webSocket = new MockWebSocketService(new MockSharedLoginDataStore("John", "123456"));
			bool message = false;
			MessagingCenter.Subscribe<IWebSocketService, CollarStatus>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString(), (s, e) =>
			{
				message = true;
			});
			CollarStatus mockItem = new CollarStatus() { CollarNumber = 1, IsConnected = false, ConnectedTo="Me",  Battery = 50, Radio = 100, IsGPSConnected = true };
			((MockWebSocketService)webSocket).SendCollarStatus(mockItem);
			Assert.True(message);
			Assert.True(itemsViewModel.Collars[0].IsConnected == false);
		}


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
