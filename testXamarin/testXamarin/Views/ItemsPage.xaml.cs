//https://stackoverflow.com/questions/31723913/how-to-overlay-elements-with-xamarin-forms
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
		ILoginDataStore LoginDataStore;
		IDeviceInfoDataStore DeviceInfoDataStore;
		IWebSocketService WSService;
		IBLEService BLEService;
		IUSBService USBService;
		ILoginService LoginService;
		IGPSPointDataStore _gpsPointDataStore;
		IGPSService GPSService;
		ICompassService CompassService;
		IDownloadFileService downloadFileService;
		IVibrationService vibrationService;

		public ItemsPage()                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  
        {
			MessagingCenter.Subscribe<object, string>(this, "UpdateLabel", (s, e) =>
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                   //this.BackgroundServiceLabel.Text = e;
					DependencyService.Get<INotificationService>().ShowToast(e);

				});
            });
			BaseDataStore = DIContainer.BaseDataStore;
			CollarDataStore = DIContainer.CollarDataStore;
			LoginDataStore = DIContainer.LoginDataStore;
			DeviceInfoDataStore = DIContainer.DeviceInfoDataStore;
			downloadFileService = DIContainer.DownloadFileService;
			vibrationService = DIContainer.VibrationService;
			
			WSService = DIContainer.WSService;
			if (!GlobalService.BleUnsupportedPlatforms.Contains(Device.RuntimePlatform))
			{
				BLEService = DIContainer.BleService;
			}
            if (GlobalService.UBBSupportedPlatforms.Contains(Device.RuntimePlatform))
            { 
                USBService = DIContainer.UsbService;
                USBService.LoadServices(BaseDataStore, CollarDataStore, downloadFileService);
                USBService.Start();
            }
			LoginService = DIContainer.LoginService;
			viewModel = new ItemsViewModel(BaseDataStore, CollarDataStore, LoginDataStore, WSService, BLEService, LoginService, vibrationService, USBService);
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
			
			if (GlobalService.EssentialsUnsupportedPlatforms.Contains(Device.RuntimePlatform) || WSService.HasNetworkAccess())
			{
				await Navigation.PushAsync(new ItemDetailPage(new ItemDetailViewModel(item, LoginDataStore, DeviceInfoDataStore)));
			}
			else
			{
                _gpsPointDataStore = DIContainer.GPSPointDataStore;
                GPSService = DIContainer.GPSService;
				CompassService = DIContainer.CompassService;
				await Navigation.PushAsync(new ItemDetailOfflinePage(new ItemDetailOfflineViewModel(GPSService, CompassService, item)));
			}

			// Manually deselect item.
			CollarsListView.SelectedItem = null;
        }

        async void Settings_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushModalAsync(new NavigationPage(new SettingsPage()));
        }

		async void About_Clicked(object sender, EventArgs e)
		{
			await Navigation.PushModalAsync(new NavigationPage(new AboutPage()));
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

			if (viewModel.Bases.Count == 0 || viewModel.Collars.Count == 0)
            viewModel.LoadItemsCommand.Execute(null);
		}
	}
}