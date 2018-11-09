using System.Text;
using Xunit;


namespace testXamarinXUnitTest
{
    public class BlePacketTest
    {
        [Fact]
        public void InitCollarTest()
        {
			testXamarin.BLEModels.Packet.Packet p = new testXamarin.BLEModels.Packet.Packet(testXamarin.BLEModels.Packet.PacketType.InitCollar)
			{
				Data = new testXamarin.BLEModels.Packet.InitCollarStruct
				{
					CollarNumber = 1,
					UnitId = 123456,
					Hash = 0
				}
			};
			byte[] bytes = p.Serialize();
			Assert.NotNull(bytes);
			string serialisedMessage = Encoding.UTF8.GetString(bytes);
			
			//valider the value in bytes for this special collar
			var pq = testXamarin.BLEModels.Packet.Packet.DeserializeAndValidate(bytes);
			try {
				testXamarin.BLEModels.Packet.InitCollarStruct payload = (testXamarin.BLEModels.Packet.InitCollarStruct)pq.Data;
				Assert.Equal(p.Data, payload);
			}
			catch {
				Assert.True(false);
			}
		}

		[Fact]
		public void QueryTest()
		{
			testXamarin.BLEModels.Packet.Packet p = new testXamarin.BLEModels.Packet.Packet(testXamarin.BLEModels.Packet.PacketType.Query)
			{
				Data = new testXamarin.BLEModels.Packet.QueryStruct
				{
					CollarNumber = 1,
					Command = 2,
					Param1 = 3,
					Param2 = 4
				}
			};
			byte[] bytes = p.Serialize();
			Assert.NotNull(bytes);
			string serialisedMessage = Encoding.UTF8.GetString(bytes);

			//valider the value in bytes for this special collar
			var pq = testXamarin.BLEModels.Packet.Packet.DeserializeAndValidate(bytes);
			try
			{
				testXamarin.BLEModels.Packet.QueryStruct payload = (testXamarin.BLEModels.Packet.QueryStruct)pq.Data;
				Assert.Equal(p.Data, payload);
			}
			catch
			{
				Assert.True(false);
			}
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
