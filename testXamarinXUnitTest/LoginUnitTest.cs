using System;
using System.Threading.Tasks;
using testXamarin.Models;
using testXamarin.Services;
using testXamarin.ViewModels;
using testXamarinXUnitTest.Mock;
using Xunit;

namespace testXamarinXUnitTest
{
    public class LoginUnitTest
    {
		public LoginUnitTest()
		{
			MockForms.Init();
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

		[Fact]
		public void SettingUsernamePropertyShouldRaisePropertyChanged()
		{
			bool invoked = false;
			ILoginService loginService = new MockLoginService();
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
			ILoginService loginService = new MockLoginService();
			var loginViewModel = new LoginViewModel(loginService);

			loginViewModel.PropertyChanged += (sender, e) =>
			{
				if (e.PropertyName.Equals("Password"))
					invoked = true;
			};
			loginViewModel.Password = "123456";

			Assert.True(invoked);
		}

		//[Fact]
		//public void AddCatalogItemCommandSendsAddProductMessageTest()
		//{
			//bool messageReceived = false;
			//var catalogService = new CatalogMockService();
			//var catalogViewModel = new CatalogViewModel(catalogService);

			//Xamarin.Forms.MessagingCenter.Subscribe<CatalogViewModel, CatalogItem>(
			//	this, MessageKeys.AddProduct, (sender, arg) =>
			//	{
			//		messageReceived = true;
			//	});
			//catalogViewModel.AddCatalogItemCommand.Execute(null);

			//Assert.True(messageReceived);
		//}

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
			ILoginService loginService = new MockLoginService();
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
			ILoginService loginService = new MockLoginService();
			var LoginViewModel = new LoginViewModel(loginService)
			{
				Password = "123456"
			};

			bool isValid = loginService.Validate(LoginViewModel.Username, LoginViewModel.Password);

			Assert.False(isValid);
		}

		[Fact]
		public void CheckIsValidatedLoginServiceWithoutUsernameTest()
		{
			ILoginDataStore loginDataStore = new MockSharedLoginDataStore(string.Empty, "123456");
			IWebSocketService webSocket = new MockWebSocketService(loginDataStore);
			ILocalize localize = new MockLocalize();
			var loginService = new LoginService(webSocket, loginDataStore, localize);

			bool isValid = loginService.IsValidated();

			Assert.False(isValid);
		}

		[Fact]
		public void CheckIsValidatedLoginServiceWithoutPasswordTest()
		{
			ILoginDataStore loginDataStore = new MockSharedLoginDataStore("John", string.Empty);
			IWebSocketService webSocket = new MockWebSocketService(loginDataStore);
			ILocalize localize = new MockLocalize();
			var loginService = new LoginService(webSocket, loginDataStore, localize);

			bool isValid = loginService.IsValidated();

			Assert.False(isValid);
		}

		[Fact]
		public void CheckIsValidatedLoginServiceWithoutNetworkTest()
		{
			ILoginDataStore loginDataStore = new MockSharedLoginDataStore("John", "123456");
			IWebSocketService webSocket = new MockWebSocketService(loginDataStore);
			((MockWebSocketService)webSocket).Network = false;
			((MockWebSocketService)webSocket).ConnectionOpen = false;
			((MockWebSocketService)webSocket).Offline = true;
			ILocalize localize = new MockLocalize();
			var loginService = new LoginService(webSocket, loginDataStore, localize);

			bool isValid = loginService.IsValidated();

			Assert.True(isValid);
		}

		[Fact]
		public void CheckIsValidatedLoginServiceWithoutConnectionOpenTest()
		{
			ILoginDataStore loginDataStore = new MockSharedLoginDataStore("John", "123456");
			IWebSocketService webSocket = new MockWebSocketService(loginDataStore);
			((MockWebSocketService)webSocket).Network = true;
			((MockWebSocketService)webSocket).ConnectionOpen = false;
			ILocalize localize = new MockLocalize();
			var loginService = new LoginService(webSocket, loginDataStore, localize);

			bool isValid = loginService.IsValidated();

			Assert.False(isValid);
		}

		[Fact]
		public void CheckIsValidatedLoginServiceSuccedTest()
		{
			ILoginDataStore loginDataStore = new MockSharedLoginDataStore("John", "123456");
			IWebSocketService webSocket = new MockWebSocketService(loginDataStore);
			((MockWebSocketService)webSocket).Network = true;
			((MockWebSocketService)webSocket).ConnectionOpen = true;
			ILocalize localize = new MockLocalize();
			var loginService = new LoginService(webSocket, loginDataStore, localize);

			bool isValid = loginService.IsValidated();

			Assert.True(isValid);
		}

		[Fact]
		public void CheckValidateLoginServiceWithoutUsernameTest()
		{
			ILoginDataStore loginDataStore = new MockSharedLoginDataStore(string.Empty, "123456");
			IWebSocketService webSocket = new MockWebSocketService(loginDataStore);

			ILocalize localize = new MockLocalize();
			var loginService = new LoginService(webSocket, loginDataStore, localize);

			bool isValid = loginService.Validate(string.Empty, "123456");

			Assert.False(isValid);
		}

		[Fact]
		public void CheckValidateLoginServiceWithoutPasswordTest()
		{
			ILoginDataStore loginDataStore = new MockSharedLoginDataStore("John", string.Empty);
			IWebSocketService webSocket = new MockWebSocketService(loginDataStore);

			ILocalize localize = new MockLocalize();
			var loginService = new LoginService(webSocket, loginDataStore, localize);

			bool isValid = loginService.Validate("John", string.Empty);

			Assert.False(isValid);
		}

		[Fact]
		public void CheckValidateLoginServiceWithoutNetworkTest()
		{
			ILoginDataStore loginDataStore = new MockSharedLoginDataStore("John", "123456");
			IWebSocketService webSocket = new MockWebSocketService(loginDataStore);
			((MockWebSocketService)webSocket).Network = false;
			((MockWebSocketService)webSocket).ConnectionOpen = false;
			ILocalize localize = new MockLocalize();
			var loginService = new LoginService(webSocket, loginDataStore, localize);

			bool isValid = loginService.Validate("John", "123456");

			Assert.True(isValid);
		}

		//https://msdn.microsoft.com/en-us/magazine/dn818493.aspx
		//https://stackoverflow.com/questions/23827877/how-to-unit-test-a-void-method-with-a-task-inside
		//https://stackoverflow.com/questions/22945080/xunit-not-awaiting-async-test

		[Fact]
		public void CheckValidateLoginServiceWithoutConnectionOpenTest() {
			ILoginDataStore loginDataStore = new MockSharedLoginDataStore("John", "123456");
			IWebSocketService webSocket = new MockWebSocketService(loginDataStore);
			((MockWebSocketService)webSocket).Network = true;
			((MockWebSocketService)webSocket).ConnectionOpen = true;
			ILocalize localize = new MockLocalize();
			var loginService = new LoginService(webSocket, loginDataStore, localize);

			bool isValid = loginService.Validate("John", "123456");


			Assert.True(isValid);
		}
	}
}
