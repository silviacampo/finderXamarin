using System;
using System.Collections.Generic;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

using testXamarin.Models;
using testXamarin.Services;
using testXamarin.ViewModels;

namespace testXamarin.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SettingsPage : ContentPage
    {
        public User Item { get; set; }
		ISharedLoginDataStore loginDataStore;

		public SettingsPage()
        {
			ISharedLoginDataStore _loginDataStore = new SharedLoginDataStore();
			IDataStore<Base> _baseDataStore = new SharedBaseDataStore();
			IDataStore<Collar> _collarDataStore = new SharedCollarDataStore();
			IWebSocketService _webSocket = new WebSocketService(_loginDataStore, _baseDataStore, _collarDataStore);
			ILoginService _loginService = new LoginService(_webSocket, _loginDataStore);
			var vm = new SettingsViewModel(_loginService);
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
			//MessagingCenter.Send(this, "AddItem", Item);
			loginDataStore.StoreCreadentials(Item.Username,Item.Password, Item.Away);
			//MessagingCenter.Send<SettingsPage, User>(this, MessagingCenterService.Items.NewCredentials.ToString(), Item);
			await Navigation.PopModalAsync();
        }
	}
}