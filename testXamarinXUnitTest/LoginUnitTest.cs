using System;
using System.Threading.Tasks;
using testXamarin.Services;
using testXamarin.ViewModels;
using Xunit;

namespace testXamarinXUnitTest
{
    public class LoginUnitTest
    {
        [Fact]
        public void Test1()
        {

        }

		[Fact]
		public async Task OrderPropertyIsNotNullAfterViewModelInitializationTest()
		{
			//var orderService = new OrderMockService();
			//var orderViewModel = new OrderDetailViewModel(orderService);

			//var order = await orderService.GetOrderAsync(1, GlobalSetting.Instance.AuthToken);
			//await orderViewModel.InitializeAsync(order);

			//Assert.NotNull(orderViewModel.Order);
		}

		[Fact]
		public void SettingUsernamePropertyShouldRaisePropertyChanged()
		{
			bool invoked = false;
			var loginService = new LoginService(new WebSocketService(new SharedLoginDataStore()),new SharedLoginDataStore());
			var loginViewModel = new LoginViewModel(loginService);

			loginViewModel.PropertyChanged += (sender, e) =>
			{
				if (e.PropertyName.Equals("Username"))
					invoked = true;
			};
			loginViewModel.Username = "John";

			Assert.True(invoked);
		}

		[Fact]
		public void SettingPasswordPropertyShouldRaisePropertyChanged()
		{
			bool invoked = false;
			var loginService = new LoginService(new WebSocketService(new SharedLoginDataStore()), new SharedLoginDataStore());
			var loginViewModel = new LoginViewModel(loginService);

			loginViewModel.PropertyChanged += (sender, e) =>
			{
				if (e.PropertyName.Equals("Password"))
					invoked = true;
			};
			loginViewModel.Password = "123456";

			Assert.True(invoked);
		}

		[Fact]
		public void AddCatalogItemCommandSendsAddProductMessageTest()
		{
			bool messageReceived = false;
			//var catalogService = new CatalogMockService();
			//var catalogViewModel = new CatalogViewModel(catalogService);

			//Xamarin.Forms.MessagingCenter.Subscribe<CatalogViewModel, CatalogItem>(
			//	this, MessageKeys.AddProduct, (sender, arg) =>
			//	{
			//		messageReceived = true;
			//	});
			//catalogViewModel.AddCatalogItemCommand.Execute(null);

			Assert.True(messageReceived);
		}

		[Fact]
		public void InvalidLoginCallDisplayInvalidLoginPromptAction()
		{
			bool invoked = false;
			ILoginService loginService = new MockLoginService();
			var loginViewModel = new LoginViewModel(loginService)
			{
				Username = "John",
				Password = "1234"
			};
			loginViewModel.DisplayInvalidLoginPrompt += () => invoked = true;
			loginViewModel.OnSubmit();

			Assert.True(invoked);
		}

		[Fact]
		public void CheckValidationPassesWhenBothPropertiesHaveDataTest()
		{
			//var mockViewModel = new MockViewModel();
			//mockViewModel.Forename.Value = "John";
			//mockViewModel.Surname.Value = "Smith";

			//bool isValid = mockViewModel.Validate();

			//Assert.True(isValid);
		}

		[Fact]
		public void CheckValidationFailsWhenOnlyUsernameHasDataTest()
		{
			ILoginService loginService = new LoginService(new WebSocketService(new SharedLoginDataStore()), new SharedLoginDataStore());
			var LoginViewModel = new LoginViewModel(loginService)
			{
				Username = "John"
			};

			bool isValid = loginService.Validate(LoginViewModel.Username, LoginViewModel.Password);

			Assert.False(isValid);
		}

		[Fact]
		public void CheckValidationFailsWhenOnlyPasswordHasDataTest()
		{
			ILoginService loginService = new LoginService(new WebSocketService(new SharedLoginDataStore()), new SharedLoginDataStore());
			var LoginViewModel = new LoginViewModel(loginService)
			{
				Password = "123456"
			};

			bool isValid = loginService.Validate(LoginViewModel.Username, LoginViewModel.Password);

			Assert.False(isValid);
		}
	}
}
