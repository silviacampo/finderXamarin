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
            if (e.Url != "about:blank") {
                LoadingLabel.IsVisible = true;
            }           
		}

		void OnNavigated(object sender, WebNavigatedEventArgs e)
		{
			var webView = sender as WebView;
			string password = viewModel.GetPassword();
            LoadingLabel.IsVisible = false;
            try
            {
				//Todo: eval in not support in wpf
              webView.Eval($"try{{ var x = document.getElementById('Input_Password').value='{password}'; var y = document.forms['login'].submit();}} catch(e){{}}");
				// System.Windows.Controls.WebBrowser browser = webView.On<System.Windows.Controls.WebBrowser>();
            }
            catch (Exception ex) { }
            
		}
	}
}