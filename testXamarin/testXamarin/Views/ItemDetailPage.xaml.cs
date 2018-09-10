using System;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

using testXamarin.Models;
using testXamarin.ViewModels;
using testXamarin.Services;

namespace testXamarin.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class ItemDetailPage : ContentPage
	{
        ItemDetailViewModel viewModel;

        public ItemDetailPage(ItemDetailViewModel viewModel)
        {
            InitializeComponent();
			var username = SharedLoginDataStore.GetCredentials().Username;
			var id = viewModel.Item.CollarNumber;
			this.Browser.Source = "https://www.google.ca/maps/@45.5144908,-73.7346981,15z";

			BindingContext = this.viewModel = viewModel;
        }

        public ItemDetailPage()
        {
            InitializeComponent();

            var item = new Collar
            {
                Name = "Item 1"
            };

			viewModel = new ItemDetailViewModel(item);
            BindingContext = viewModel;
        }

		private void BackClicked(object sender, EventArgs e)
		{
			// Check to see if there is anywhere to go back to
			if (Browser.CanGoBack)
			{
				Browser.GoBack();
			}
			else
			{ // If not, leave the view
				Navigation.PopAsync();
			}
		}

		private void ForwardClicked(object sender, EventArgs e)
		{
			if (Browser.CanGoForward)
			{
				Browser.GoForward();
			}
		}

		void OnNavigating(object sender, WebNavigatingEventArgs e)
		{
			LoadingLabel.IsVisible = true;
		}

		void OnNavigated(object sender, WebNavigatedEventArgs e)
		{
			LoadingLabel.IsVisible = false;
		}
	}
}