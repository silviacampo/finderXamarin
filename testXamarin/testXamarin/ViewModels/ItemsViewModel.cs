using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;

using Xamarin.Forms;

using testXamarin.Models;
using testXamarin.Services;
using System.Collections.Generic;
using System.Linq;
using System.Collections.Specialized;

namespace testXamarin.ViewModels
{
	public class ItemsViewModel : BaseViewModel
    {
        public ObservableCollection<Base> Bases { get; set; }
		public ObservableCollection<Collar> Collars { get; set; }
		public Command LoadItemsCommand { get; set; }

		public IDataStore<Base> _baseDataStore;
		public IDataStore<Collar> _collarDataStore;

		public ItemsViewModel(IDataStore<Base> baseDataStore, IDataStore<Collar> collarDataStore)
        {
            Title = "Finder";
            Bases = new ObservableCollection<Base>();
			Collars = new ObservableCollection<Collar>();
			_baseDataStore = baseDataStore;
			_collarDataStore = collarDataStore;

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

			MessagingCenter.Subscribe<IWebSocketService, List<Base>>(this, MessagingCenterService.Items.StoreBases.ToString(), (obj, items) =>
			{
				Bases = new ObservableCollection<Base>();
				foreach (Base b in items as List<Base>)
				{
					Bases.Add(b);
				}
			});

			MessagingCenter.Subscribe<IWebSocketService, Base>(this, MessagingCenterService.Items.NewBase.ToString(), (obj, item) =>
			{
				Base b = item as Base;
				Bases.Add(b);
			});

			MessagingCenter.Subscribe<IWebSocketService, BaseCore>(this, MessagingCenterService.Items.UpdateBaseCore.ToString(), (obj, item) =>
			{
				BaseCore bc = item as BaseCore;
				var found = Bases.FirstOrDefault(x => x.BaseNumber == bc.BaseNumber);
				found.Name = bc.Name;
				//Bases.Remove(found);
				//Bases.Add(found);
			});

			MessagingCenter.Subscribe<IWebSocketService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), (obj, item) =>
			{
				BaseStatus bc = item as BaseStatus;
				var found = Bases.FirstOrDefault(x => x.BaseNumber == bc.BaseNumber);
				found.IsConnected = bc.IsConnected;
				found.IsCharging = bc.IsCharging;
				found.IsPlugged = bc.IsPlugged;
				found.Battery = bc.Battery;
				found.HasBattery = bc.HasBattery;
				found.Radio = bc.Radio;
			});

			MessagingCenter.Subscribe<IWebSocketService, int>(this, MessagingCenterService.Items.RemoveBase.ToString(), (obj, item) =>
			{
				var found = Bases.FirstOrDefault(x => x.BaseNumber == item);
				Bases.Remove(found);
			});

			MessagingCenter.Subscribe<IWebSocketService, List<Collar>>(this, MessagingCenterService.Items.StoreCollars.ToString(), (obj, items) =>
			{
				Collars = new ObservableCollection<Collar>();
				foreach (Collar b in items as List<Collar>)
				{
					Collars.Add(b);
				}
			});

			MessagingCenter.Subscribe<IWebSocketService, Collar>(this, MessagingCenterService.Items.NewCollar.ToString(), (obj, item) =>
			{
				Collar b = item as Collar;
				Collars.Add(b);
			});

			MessagingCenter.Subscribe<IWebSocketService, CollarCore>(this, MessagingCenterService.Items.UpdateCollarCore.ToString(), (obj, item) =>
			{
				CollarCore b = item as CollarCore;
				var found = Collars.FirstOrDefault(x => x.CollarNumber == b.CollarNumber);
				found.Name = b.Name;
			});

			MessagingCenter.Subscribe<IWebSocketService, CollarStatus>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString(), (obj, item) =>
			{
                try{
                    CollarStatus b = item as CollarStatus;
                    var found = Collars.FirstOrDefault(x => x.CollarNumber == b.CollarNumber);
                    found.IsConnected = b.IsConnected;
                    found.IsGPSConnected = b.IsGPSConnected;
                    found.Battery = b.Battery;
                    found.Radio = b.Radio; 
                }
                catch(Exception e){
                }

			});

			MessagingCenter.Subscribe<IWebSocketService, int>(this, MessagingCenterService.Items.RemoveCollar.ToString(), (obj, item) =>
			{
				var found = Collars.FirstOrDefault(x => x.CollarNumber == item);
				Collars.Remove(found);
			});

			MessagingCenter.Subscribe<IBLEService, Base>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), (obj, item) =>
			{
				Base b = item as Base;
				Bases.RemoveAt(Bases.IndexOf(b));
				Bases.Add(b);
			});

			MessagingCenter.Subscribe<IBLEService, Collar>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString(), (obj, item) =>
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
                var items = await _baseDataStore.GetItemsAsync(true);
                foreach (var item in items)
                {
                    Bases.Add(item);
                }

				Collars.Clear();
				var collars = await _collarDataStore.GetItemsAsync(true);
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