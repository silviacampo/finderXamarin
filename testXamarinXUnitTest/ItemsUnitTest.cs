using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using testXamarin.Models;
using testXamarin.Services;
using testXamarin.ViewModels;
using Xamarin.Forms;
using Xunit;

namespace testXamarinXUnitTest
{
    public class ItemsUnitTest
    {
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
			var itemsViewModel = new ItemsViewModel(baseDataStore, collarDataStore);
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
			var itemsViewModel = new ItemsViewModel(baseDataStore, collarDataStore);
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
			var itemsViewModel = new ItemsViewModel(baseDataStore, collarDataStore);

			IWebSocketService webSocket = new MockWebSocketService(new MockSharedLoginDataStore("John", "123456"));
			bool message = false;
			Xamarin.Forms.MessagingCenter.Subscribe<object, List<Base>>(this, MessagingCenterService.Items.StoreBases.ToString(), (s, e) =>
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
