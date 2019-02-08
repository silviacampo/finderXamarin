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
			
			Browser.Source = viewModel.GetMapUrl();			

			BindingContext = this.viewModel = viewModel;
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

		async System.Threading.Tasks.Task OnNavigatedAsync(object sender, WebNavigatedEventArgs e)
		{
			var webView = sender as WebView;
			var js = $"var pass = document.getElementsById('password'); pass.value({viewModel.GetPassword()})";
			await webView.EvaluateJavaScriptAsync(js);
			LoadingLabel.IsVisible = false;
		}
	}
}