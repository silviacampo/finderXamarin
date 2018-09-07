using System;
using System.Collections.Generic;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

using testXamarin.Models;

namespace testXamarin.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SettingsPage : ContentPage
    {
        public User Item { get; set; }

        public SettingsPage()
        {
            InitializeComponent();

            Item = new User
            {
                Username = "Item name",
                Password = "This is an item description."
            };

            BindingContext = this;
        }

        async void Save_Clicked(object sender, EventArgs e)
        {
            MessagingCenter.Send(this, "AddItem", Item);
            await Navigation.PopModalAsync();
        }

		void iamaway_Toogled(object sender, ToggledEventArgs e)
		{
			var test = String.Format("Switch is now {0}", e.Value);
		}
	}
}