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
		ISharedLoginDataStore loginDataStore;

		public ItemDetailPage(ItemDetailViewModel viewModel)
        {
            InitializeComponent();
			loginDataStore = new SharedLoginDataStore();
			var username = loginDataStore.GetCredentials().Username;
			var password = loginDataStore.GetCredentials().Password;
			var id = viewModel.Item.CollarNumber;
			Browser.Source = GlobalService.mapURL + $"?username={username}&password={password}&collarnumber={id}";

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