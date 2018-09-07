using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;

using Xamarin.Forms;

using testXamarin.Models;
using testXamarin.Views;
using testXamarin.Services;
using System.Collections.Generic;

namespace testXamarin.ViewModels
{
    public class ItemsViewModel : BaseViewModel
    {
        public ObservableCollection<Base> Bases { get; set; }
		public ObservableCollection<Collar> Collars { get; set; }
		public Command LoadItemsCommand { get; set; }

        public ItemsViewModel()
        {
            Title = "Browse";
            Bases = new ObservableCollection<Base>();
			Collars = new ObservableCollection<Collar>();

			LoadItemsCommand = new Command(async () => await ExecuteLoadItemsCommand());

			//MessagingCenter.Subscribe<SettingsPage, Base>(this, "AddItem", async (obj, item) =>
			//{
			//  var _item = item as Base;
			//  Bases.Add(_item);
			//  await BaseDataStore.AddItemAsync(_item);
			//});

			//MessagingCenter.Subscribe<SettingsPage, Collar>(this, "AddItem", async (obj, item) =>
			//{
			//	var _item = item as Collar;
			//	Collars.Add(_item);
			//	await CollarDataStore.AddItemAsync(_item);
			//});

			MessagingCenter.Subscribe<WebSocketService, List<Base>>(this, "StoreBases", (obj, items) =>
			{
				Bases = new ObservableCollection<Base>();
				foreach (Base b in items as List<Base>)
				{
					Bases.Add(b);
				}
			});

			MessagingCenter.Subscribe<WebSocketService, Base>(this, "UpdateBase", (obj, item) =>
			{
				Base b = item as Base;
				Bases.RemoveAt(Bases.IndexOf(b));
				Bases.Add(b);
			});

			MessagingCenter.Subscribe<WebSocketService, List<Collar>>(this, "StoreCollars", (obj, items) =>
			{
				Collars = new ObservableCollection<Collar>();
				foreach (Collar b in items as List<Collar>)
				{
					Collars.Add(b);
				}
			});
			MessagingCenter.Subscribe<WebSocketService, Collar>(this, "UpdateCollar", (obj, item) =>
			{
				Collar b = item as Collar;
				Collars.RemoveAt(Collars.IndexOf(b));
				Collars.Add(b);
			});

			MessagingCenter.Subscribe<BLE, Base>(this, "UpdateBase", (obj, item) =>
			{
				Base b = item as Base;
				Bases.RemoveAt(Bases.IndexOf(b));
				Bases.Add(b);
			});

			MessagingCenter.Subscribe<BLE, Collar>(this, "UpdateCollar", (obj, item) =>
			{
				Collar b = item as Collar;
				Collars.RemoveAt(Collars.IndexOf(b));
				Collars.Add(b);
			});
		}

        async Task ExecuteLoadItemsCommand()
        {
            if (IsBusy)
                return;

            IsBusy = true;

            try
            {
                Bases.Clear();
                var items = await BaseDataStore.GetItemsAsync(true);
                foreach (var item in items)
                {
                    Bases.Add(item);
                }

				Collars.Clear();
				var collars = await CollarDataStore.GetItemsAsync(true);
				foreach (var item in collars)
				{
					Collars.Add(item);
				}
			}
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}