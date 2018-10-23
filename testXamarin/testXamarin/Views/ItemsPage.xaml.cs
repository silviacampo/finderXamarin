using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using testXamarin.Models;
using testXamarin.ViewModels;
using testXamarin.Services;
using Autofac;

namespace testXamarin.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class ItemsPage : ContentPage
	{
        ItemsViewModel viewModel;
		public IDataStore<Base> BaseDataStore;
		public IDataStore<Collar> CollarDataStore;
		ISharedLoginDataStore LoginDataStore;
		IWebSocketService WSService;
		IBLEService BLEService;
		ILoginService LoginService;
		IGPSService GPSService;
		ICompassService CompassService;

		public ItemsPage()
        {
			MessagingCenter.Subscribe<object, string>(this, "UpdateLabel", (s, e) =>
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                   this.BackgroundServiceLabel.Text = e;
                     
                });
            });
			BaseDataStore = App.BaseDataStore;
			CollarDataStore = App.CollarDataStore;
			LoginDataStore = App.LoginDataStore;
			WSService = App.WSService;
			BLEService = App.BleService;
			LoginService = App.LoginService;
			viewModel = new ItemsViewModel(BaseDataStore, CollarDataStore, LoginDataStore, WSService, BLEService, LoginService);
			BindingContext = viewModel;

			InitializeComponent();

		}

		void OnBaseSelected(object sender, SelectedItemChangedEventArgs args)
		{
			var item = args.SelectedItem as Base;
			if (item == null)
				return;
			// Manually deselect item.
			ItemsListView.SelectedItem = null;
		}

		async void OnCollarSelected(object sender, SelectedItemChangedEventArgs args)
        {
            var item = args.SelectedItem as Collar;
            if (item == null)
                return;
			
			if (WSService.HasNetworkAccess())
			{
				await Navigation.PushAsync(new ItemDetailPage(new ItemDetailViewModel(item, LoginDataStore)));
			}
			else
			{
				GPSService = App.GPSService;
				CompassService = App.CompassService;
				await Navigation.PushAsync(new ItemDetailOfflinePage(new ItemDetailOfflineViewModel(GPSService, CompassService, item)));
			}

			// Manually deselect item.
			CollarsListView.SelectedItem = null;
        }

        async void Settings_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushModalAsync(new NavigationPage(new SettingsPage()));
        }

		void WebSocketStatus_Clicked(object sender, EventArgs e)
		{
			viewModel.ResetWS();
		}
		void BLEStatus_Clicked(object sender, EventArgs e)
		{
			viewModel.ResetBLE();
		}

		protected override void OnAppearing()
		{
			base.OnAppearing();

			if (viewModel.Bases.Count == 0 && viewModel.Collars.Count == 0)
            viewModel.LoadItemsCommand.Execute(null);
		}
	}
}