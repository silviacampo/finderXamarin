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

		public SettingsPage()
        {
            InitializeComponent();
			loginDataStore = new SharedLoginDataStore();
			Item = loginDataStore.GetCredentials();

			BindingContext = this;
        }

        async void Save_Clicked(object sender, EventArgs e)
        {
			//MessagingCenter.Send(this, "AddItem", Item);
			loginDataStore.StoreCreadentials(Item.Username,Item.Password, Item.Away);
			MessagingCenter.Send<SettingsPage, User>(this, MessagingCenterService.Items.NewCredentials.ToString(), Item);
			await Navigation.PopModalAsync();
        }
	}
}