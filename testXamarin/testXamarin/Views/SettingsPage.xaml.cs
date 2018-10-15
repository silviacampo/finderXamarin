using System;
using System.Collections.Generic;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

using testXamarin.Models;
using testXamarin.Services;
using testXamarin.ViewModels;
using System.Threading.Tasks;

namespace testXamarin.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SettingsPage : ContentPage
    {
        public User Item { get; set; }
		ISharedLoginDataStore loginDataStore;
		IBLEService bleService;
		IWebSocketService webSocket;
		SettingsViewModel vm;

		public SettingsPage()
        {
			ISharedLoginDataStore _loginDataStore = new SharedLoginDataStore();
			IDataStore<Base> _baseDataStore = new SharedBaseDataStore();
			IDataStore<Collar> _collarDataStore = new SharedCollarDataStore();
			webSocket = new WebSocketService(_loginDataStore, _baseDataStore, _collarDataStore);
			ILoginService _loginService = new LoginService(webSocket, _loginDataStore);
			bleService = new BLEService(_baseDataStore, _collarDataStore);
			vm = new SettingsViewModel(_loginService);
			this.BindingContext = vm;
			vm.DisplayInvalidLoginPrompt += () => DisplayAlert("Error", "Invalid Login, try again", "OK");

			InitializeComponent();
			loginDataStore = new SharedLoginDataStore();
			Item = loginDataStore.GetCredentials();

			BindingContext = this;

			Username.Completed += (object sender, EventArgs e) =>
			{
				Password.Focus();
			};

			Password.Completed += (object sender, EventArgs e) =>
			{
				Away.Focus();
			};

			Away.Toggled += (object sender, ToggledEventArgs e) =>
			{
				//vm.SubmitCommand.Execute(null);
			};
		}

		async void Save_Clicked(object sender, EventArgs e)
        {
			if (string.IsNullOrEmpty(Item.Username) || string.IsNullOrEmpty(Item.Password))
			{
				vm.DisplayInvalidLoginPrompt();
			}
			else if (webSocket.ReConnect(Item.Username, Item.Password, Item.Away))
			{
				loginDataStore.StoreCreadentials(Item.Username, Item.Password, Item.Away);
				bleService.Stop();
				if (!Item.Away)
					bleService.Start();
				MessagingCenter.Send<object, string>(this, MessagingCenterService.Items.UpdateLabel.ToString(), "Settings updated");
				await Navigation.PopModalAsync();
			}
			else {
				vm.DisplayInvalidLoginPrompt();
			}

        }
	}
}