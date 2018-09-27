using System;
using System.Collections.Generic;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

using testXamarin.Models;
using testXamarin.Services;

namespace testXamarin.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SettingsPage : ContentPage
    {
        public User Item { get; set; }
		ISharedLoginDataStore loginDataStore;
		IWebSocketService webSocket;

		public SettingsPage()
        {
            InitializeComponent();
			loginDataStore = new SharedLoginDataStore();
			Item = loginDataStore.GetCredentials();

			webSocket = new WebSocketService(loginDataStore);

			BindingContext = this;
        }

        async void Save_Clicked(object sender, EventArgs e)
        {
			//MessagingCenter.Send(this, "AddItem", Item);
			loginDataStore.StoreCreadentials(Item.Username,Item.Password, Item.Away);
			//webSocket.Stop();
			//webSocket.Start();
			await Navigation.PopModalAsync();
        }
	}
}