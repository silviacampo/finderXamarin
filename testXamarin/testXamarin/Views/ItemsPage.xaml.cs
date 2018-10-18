using System;
using System.Linq;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using testXamarin.Models;
using testXamarin.ViewModels;
using testXamarin.Services;
using System.Collections.Specialized;
using Xamarin.Essentials;
using System.Collections.ObjectModel;

namespace testXamarin.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class ItemsPage : ContentPage
	{
        ItemsViewModel viewModel;
		public IDataStore<Base> BaseDataStore = DependencyService.Get<IDataStore<Base>>() ?? new SharedBaseDataStore();
		public IDataStore<Collar> CollarDataStore = DependencyService.Get<IDataStore<Collar>>() ?? new SharedCollarDataStore();

		public ItemsPage()
        {
            MessagingCenter.Subscribe<object, string>(this, "UpdateLabel", (s, e) =>
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                   this.BackgroundServiceLabel.Text = e;
                     
                });
            });
			ISharedLoginDataStore loginDataStore = new SharedLoginDataStore();
			IWebSocketService wsService = new WebSocketService(loginDataStore,BaseDataStore, CollarDataStore);
			IBLEService bleService = new BLEService(BaseDataStore, CollarDataStore);
			ILoginService loginService = new LoginService(wsService,loginDataStore);
			viewModel = new ItemsViewModel(BaseDataStore, CollarDataStore, loginDataStore, wsService, bleService, loginService);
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
			ISharedLoginDataStore loginDataStore = new SharedLoginDataStore();
			IWebSocketService webSocket = new WebSocketService(loginDataStore, this.BaseDataStore, this.CollarDataStore);
			//if (webSocket.HasNetworkAccess())
			//{
			//	await Navigation.PushAsync(new ItemDetailPage(new ItemDetailViewModel(item, loginDataStore)));
			//}
			//else
			//{
				IGPSService gpsService = new GPSService();
				ICompassService compassService = new CompassService();
				await Navigation.PushAsync(new ItemDetailOfflinePage(new ItemDetailOfflineViewModel(gpsService, compassService, item)));
			//}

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