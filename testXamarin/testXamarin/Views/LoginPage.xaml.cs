using System;
using System.Threading.Tasks;
using testXamarin.Models;
using testXamarin.Services;
using testXamarin.ViewModels;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace testXamarin.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class LoginPage : ContentPage
	{
		//private static ILogger logger = DependencyService.Get<ILogManager>().GetLog();

		public LoginPage ()
		{
			ISharedLoginDataStore _loginDataStore = new SharedLoginDataStore();
			IDataStore<Base> _baseDataStore = new SharedBaseDataStore();
			IDataStore<Collar> _collarDataStore = new SharedCollarDataStore();
			IWebSocketService _webSocket = new WebSocketService(_loginDataStore, _baseDataStore, _collarDataStore);			
			ILoginService _loginService = new LoginService(_webSocket, _loginDataStore);
			var vm = new LoginViewModel(_loginService);
			this.BindingContext = vm;
			vm.DisplayInvalidLoginPrompt += () => DisplayAlert("Error", "Invalid Login, try again", "OK");

			InitializeComponent();

			Username.Completed += (object sender, EventArgs e) =>
			{
				Password.Focus();
			};

			Password.Completed += (object sender, EventArgs e) =>
			{
				vm.SubmitCommand.Execute(null);
			};

			//logger.Debug("Debug Clicked");
		}
	}
}