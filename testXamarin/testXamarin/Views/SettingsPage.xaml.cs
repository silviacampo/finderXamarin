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
		IBLEService bleService;

		public SettingsPage()
        {
			ILoginDataStore _loginDataStore = DIContainer.LoginDataStore;
			IDataStore<Base> _baseDataStore = DIContainer.BaseDataStore;
			IDataStore<Collar> _collarDataStore = DIContainer.CollarDataStore;
			IWebSocketService webSocket = DIContainer.WSService;
			ILoginService loginService = DIContainer.LoginService;
			
			if (!GlobalService.BleUnsupportedPlatforms.Contains(Device.RuntimePlatform))
			{
				bleService = DIContainer.BleService;
			}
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
				TotalSilence.Focus();
			};

			TotalSilence.Toggled += (object sender, ToggledEventArgs e) =>
			{
				Language.Focus();
			};

			Language.SelectedIndexChanged += (object sender, EventArgs e) =>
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