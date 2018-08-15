using System;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

using testXamarin.Models;
using testXamarin.ViewModels;

namespace testXamarin.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class ItemDetailPage : ContentPage
	{
        ItemDetailViewModel viewModel;

        public ItemDetailPage(ItemDetailViewModel viewModel)
        {
            InitializeComponent();

			this.Browser.Source = "https://www.google.ca/maps/@45.5144908,-73.7346981,15z";

			BindingContext = this.viewModel = viewModel;
        }

        public ItemDetailPage()
        {
            InitializeComponent();

            var item = new Collar
            {
                Name = "Item 1",
                Description = "This is an item description."
            };

			this.Browser.Source = "http://xamarin.com";

			viewModel = new ItemDetailViewModel(item);
            BindingContext = viewModel;
        }

		private void backClicked(object sender, EventArgs e)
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

		private void forwardClicked(object sender, EventArgs e)
		{
			if (Browser.CanGoForward)
			{
				Browser.GoForward();
			}
		}

		void webOnNavigating(object sender, WebNavigatingEventArgs e)
		{
			LoadingLabel.IsVisible = true;
		}

		void webOnEndNavigating(object sender, WebNavigatedEventArgs e)
		{
			LoadingLabel.IsVisible = false;
		}
	}
}