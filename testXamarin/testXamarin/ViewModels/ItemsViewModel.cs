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
using System.ComponentModel;

namespace testXamarin.ViewModels
{
	public class ItemsViewModel : BaseViewModel
	{
        public ObservableCollection<Base> Bases { get; set; }
		public ObservableCollection<Collar> Collars { get; set; }
		public Command LoadItemsCommand { get; set; }

		public IDataStore<Base> _baseDataStore;
		public IDataStore<Collar> _collarDataStore;
		public ISharedLoginDataStore _loginDataStore;

		public IWebSocketService _wsService;
		public IBLEService _bleService;
		public ILoginService _loginService;

		string bleScanningIcon = "bluetoothsearching.png";
		string bleNotScanningIcon = "bluetooth.png";
		string bleStopIcon = "bluetoothdisabled.png";

		string wsOpenIcon = "link.png";
		string wsClosedIcon = "unlink.png";

		public User User { get; set; }

		public ItemsViewModel(IDataStore<Base> baseDataStore, IDataStore<Collar> collarDataStore, ISharedLoginDataStore loginDataStore, IWebSocketService wsService, IBLEService bleService, ILoginService loginService)
        {
            Title = "Finder";
            Bases = new ObservableCollection<Base>();
			Collars = new ObservableCollection<Collar>();
			_baseDataStore = baseDataStore;
			_collarDataStore = collarDataStore;
			_loginDataStore = loginDataStore;

			_wsService = wsService;
			_bleService =bleService;
			_loginService = loginService;

			User = _loginDataStore.GetCredentials();

			if (!User.Away)
				_bleService.Start();

			LoadWebSocketStatus();
			LoadBLEStatus();

			LoadItemsCommand = new Command(async () => await ExecuteLoadItemsCommand());

			MessagingCenter.Subscribe<object, bool>(this, MessagingCenterService.Items.WSStatus.ToString(), (s, e) =>
			{
				WebSocketStatus = e? wsOpenIcon : wsClosedIcon;
			});

			MessagingCenter.Subscribe<object, int>(this, MessagingCenterService.Items.BLEStatus.ToString(), (s, e) =>
			{
				BLEStatus = e==2? bleScanningIcon : (e==1? bleNotScanningIcon: bleStopIcon); 
			});

			MessagingCenter.Subscribe<IWebSocketService, List<Base>>(this, MessagingCenterService.Items.StoreBases.ToString(), (obj, items) =>
			{
				Bases.Clear();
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
			});

			MessagingCenter.Subscribe<IWebSocketService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), (obj, item) =>
			{
				BaseStatus bc = item as BaseStatus;
				var found = Bases.FirstOrDefault(x => x.BaseNumber == bc.BaseNumber);
				found.IsConnected = bc.IsConnected;
				found.ConnectedTo = bc.ConnectedTo;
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
				Collars.Clear();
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
					found.BaseNumber = b.BaseNumber;
                    found.IsConnected = b.IsConnected;
					found.ConnectedTo = b.ConnectedTo;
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

			MessagingCenter.Subscribe<IBLEService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), (obj, item) =>
			{
				BaseStatus bc = item as BaseStatus;
				var found = Bases.FirstOrDefault(x => x.BaseNumber == bc.BaseNumber);
				found.IsConnected = bc.IsConnected;
				found.ConnectedTo = bc.ConnectedTo;
				found.IsCharging = bc.IsCharging;
				found.IsPlugged = bc.IsPlugged;
				found.Battery = bc.Battery;
				found.HasBattery = bc.HasBattery;
				found.Radio = bc.Radio;
				VibrationService.Vibrate();
			});

			MessagingCenter.Subscribe<IBLEService, Collar>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString(), (obj, item) =>
			{
				Collar b = item as Collar;
				Collars.RemoveAt(Collars.IndexOf(b));
				Collars.Add(b);
				VibrationService.Vibrate();
			});
		}

		public void ResetWS()
		{
			_loginService.ReValidate(User.Username, User.Password, User.Away);
			MessagingCenter.Send<object, string>(this, MessagingCenterService.Items.UpdateLabel.ToString(), "WebSocket Restart");
		}

		public void ResetBLE()
		{
			_bleService.Stop();
			if (!User.Away)
				_bleService.Start();
			MessagingCenter.Send<object, string>(this, MessagingCenterService.Items.UpdateLabel.ToString(), "BLE Restart");
		}

		private void LoadBLEStatus()
		{
			BLEStatus = _bleService.IsScanning()? bleScanningIcon:bleStopIcon;
		}

		private void LoadWebSocketStatus()
		{
			WebSocketStatus = _wsService.HasConnectionOpen()? wsOpenIcon : wsClosedIcon;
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