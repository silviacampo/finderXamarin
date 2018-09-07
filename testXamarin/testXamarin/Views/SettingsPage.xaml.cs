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

        public SettingsPage()
        {
            InitializeComponent();

			Item = SharedLoginDataStore.GetCredentials();

            BindingContext = this;
        }

        async void Save_Clicked(object sender, EventArgs e)
        {
			//MessagingCenter.Send(this, "AddItem", Item);
			SharedLoginDataStore.StoreCreadentials(Item.Username,Item.Password, Item.Away);
			await Navigation.PopModalAsync();
        }
	}
}