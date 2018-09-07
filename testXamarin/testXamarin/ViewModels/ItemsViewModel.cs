using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;

using Xamarin.Forms;

using testXamarin.Models;
using testXamarin.Views;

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

            MessagingCenter.Subscribe<SettingsPage, Base>(this, "AddItem", async (obj, item) =>
            {
                var _item = item as Base;
                Bases.Add(_item);
                await BaseDataStore.AddItemAsync(_item);
            });

			MessagingCenter.Subscribe<SettingsPage, Collar>(this, "AddItem", async (obj, item) =>
			{
				var _item = item as Collar;
				Collars.Add(_item);
				await CollarDataStore.AddItemAsync(_item);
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