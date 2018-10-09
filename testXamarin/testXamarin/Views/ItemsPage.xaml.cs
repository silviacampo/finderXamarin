using System;
using System.Linq;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using testXamarin.Models;
using testXamarin.ViewModels;
using testXamarin.Services;
using System.Collections.Specialized;
using Xamarin.Essentials;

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
            InitializeComponent();

			BaseDataStore = DependencyService.Get<IDataStore<Base>>() ?? new SharedBaseDataStore();
		    CollarDataStore = DependencyService.Get<IDataStore<Collar>>() ?? new SharedCollarDataStore();

		MessagingCenter.Subscribe<object, string>(this, "UpdateLabel", (s, e) =>
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                   this.BackgroundServiceLabel.Text = e;
                     
                });
            });

			BindingContext = viewModel = new ItemsViewModel(BaseDataStore, CollarDataStore);

			
		}

		async void OnBaseSelected(object sender, SelectedItemChangedEventArgs args)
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
			IDataStore<Base> baseDataStore = new SharedBaseDataStore();
			IDataStore<Collar> collarDataStore = new SharedCollarDataStore();
			IWebSocketService webSocket = new WebSocketService(loginDataStore, baseDataStore, collarDataStore);

			if (webSocket.HasNetworkAccess() && !webSocket.HasServerDown())
            await Navigation.PushAsync(new ItemDetailPage(new ItemDetailViewModel(item, loginDataStore)));
			else
			await Navigation.PushAsync(new ItemDetailOfflinePage(new ItemDetailOfflineViewModel(item)));

			// Manually deselect item.
			CollarsListView.SelectedItem = null;
        }

        async void AddItem_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushModalAsync(new NavigationPage(new SettingsPage()));
        }

		protected override void OnAppearing()
		{
			base.OnAppearing();

			if (viewModel.Bases.Count == 0 && viewModel.Collars.Count == 0)
            viewModel.LoadItemsCommand.Execute(null);

            this.BackgroundServiceLabel.Text = Preferences.Get(PreferencesService.Items.collars.ToString(), String.Empty);
            BLEService.basesAvailable = viewModel.Bases.ToList();
			BLEService.collarsAvailable = viewModel.Collars.ToList();
		}
	}
}