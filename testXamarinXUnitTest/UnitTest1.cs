using System;
using System.Threading.Tasks;
using Xunit;

namespace testXamarinXUnitTest
{
    public class UnitTest1
    {
		//[Fact]
		//public void Test1()
		//{

		//}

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
