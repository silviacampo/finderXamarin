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
		SettingsViewModel vm;

		public SettingsPage()
        {
			ISharedLoginDataStore _loginDataStore = new SharedLoginDataStore();
			IDataStore<Base> _baseDataStore = new SharedBaseDataStore();
			IDataStore<Collar> _collarDataStore = new SharedCollarDataStore();
			IWebSocketService webSocket = new WebSocketService(_loginDataStore, _baseDataStore, _collarDataStore);
			ILoginService loginService = new LoginService(webSocket, _loginDataStore);
			IBLEService bleService = new BLEService(_baseDataStore, _collarDataStore);
			
			vm = new SettingsViewModel(loginService, bleService, webSocket, _loginDataStore);
			this.BindingContext = vm;
			vm.DisplayInvalidLoginPrompt += () => DisplayAlert("Error", "Invalid Settings, try again", "OK");

			InitializeComponent();
			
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
			if (vm.Submit())
				await Navigation.PopModalAsync();
        }
	}
}