using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using Xamarin.Forms;
using testXamarin.Models;
using testXamarin.Services;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;

namespace testXamarin.ViewModels
{
	public class ItemsViewModel : BaseViewModel, IDisposable
    {
        public ObservableCollection<Base> Bases { get; set; }
        public ObservableCollection<Collar> Collars { get; set; }
        public Command LoadItemsCommand { get; set; }

        public IDataStore<Base> _baseDataStore;
        public IDataStore<Collar> _collarDataStore;
        public ILoginDataStore _loginDataStore;

        public IWebSocketService _wsService;
        public IBLEService _bleService;
        public ILoginService _loginService;
		public IVibrationService _vibrationService;
		public IUSBService _usbService;
		protected static ILogger _logger;

		string bleScanningIcon = "bluetoothsearching.png";
        string bleNotScanningIcon = "bluetooth.png";
        string bleStopIcon = "bluetoothdisabled.png";
        string usbIcon = "usb.png";

        string wsOpenIcon = "link.png";
        string wsClosedIcon = "unlink.png";

        public User User { get; set; }

		public bool SubscriptionPaid { get; set; }

        public ItemsViewModel(IDataStore<Base> baseDataStore, IDataStore<Collar> collarDataStore, ILoginDataStore loginDataStore, IWebSocketService wsService, IBLEService bleService, ILoginService loginService, IVibrationService vibrationService, IUSBService usbService, ILogManager logManager)
        {
            Title = AppResources.AppTitle;
			
            Bases = new ObservableCollection<Base>();
            Collars = new ObservableCollection<Collar>();
            _baseDataStore = baseDataStore;
            _collarDataStore = collarDataStore;
            _loginDataStore = loginDataStore;

            _wsService = wsService;
            _bleService = bleService;
            _loginService = loginService;
			_vibrationService = vibrationService;
			_usbService = usbService;

			_logger = logManager.GetLog();

			User = _loginDataStore.GetCredentials();

            MissingSubscription = User?.MissingSubscription ?? false;

			OpenWebCommand = new Command(() => Device.OpenUri(new Uri(GlobalService.missingSubscriptionURL)));

			if (!GlobalService.BleUnsupportedPlatforms.Contains(Device.RuntimePlatform))
                if (!User.Away)
                    _bleService.Start();

            LoadWebSocketStatus();
            LoadBLEStatus();

            LoadItemsCommand = new Command(() => ExecuteLoadItemsCommand());

            bool IsMobile = !(Device.RuntimePlatform == Device.WPF || Device.RuntimePlatform == Device.macOS);

            MessagingCenter.Subscribe<IWebSocketService, bool>(this, MessagingCenterService.Items.WSStatus.ToString(), (s, e) =>
            {
                WebSocketStatus = e ? wsOpenIcon : wsClosedIcon;
            });

            MessagingCenter.Subscribe<IBaseComService, int>(this, MessagingCenterService.Items.BLEStatus.ToString(), (s, e) =>
            {
                BLEStatus = e == 2 ? bleScanningIcon : (e == 1 ? bleNotScanningIcon : bleStopIcon);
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
                try
                {
                    CollarStatus b = item as CollarStatus;
                    var found = Collars.FirstOrDefault(x => x.CollarNumber == b.CollarNumber);
                    found.BaseNumber = b.BaseNumber;
                    found.IsConnected = b.IsConnected;
                    found.ConnectedTo = b.ConnectedTo;
                    found.IsGPSConnected = b.IsGPSConnected;
                    found.Battery = b.Battery;
                    found.Radio = b.Radio;
                }
                catch (Exception e)
                {
					_logger.Error("ItemsViewModel: " + e.Message);
				}

            });

            MessagingCenter.Subscribe<IWebSocketService, int>(this, MessagingCenterService.Items.RemoveCollar.ToString(), (obj, item) =>
            {
                var found = Collars.FirstOrDefault(x => x.CollarNumber == item);
                Collars.Remove(found);
            });

            MessagingCenter.Subscribe<IBaseComService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), (obj, item) =>
            {
                BaseStatus bc = item as BaseStatus;
                var found = Bases.FirstOrDefault(x => x.BaseNumber == bc.BaseNumber);
                if (found != null)
                {
                    found.IsConnected = bc.IsConnected;
                    found.ConnectedTo = bc.ConnectedTo;
                    found.IsCharging = bc.IsCharging;
                    found.IsPlugged = bc.IsPlugged;
                    found.Battery = bc.Battery;
                    found.HasBattery = bc.HasBattery;
                    found.Radio = bc.Radio;

					if (IsMobile &&(User == null || !User.TotalSilence))
					{
						_vibrationService.Vibrate();
					}
				}
            });

            MessagingCenter.Subscribe<IBaseComService, CollarStatus>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString(), (obj, bc) =>
            {
                CollarStatus b = bc as CollarStatus;
                var found = Collars.FirstOrDefault(x => x.CollarNumber == bc.CollarNumber);
				if (found != null)
				{
					found.IsConnected = bc.IsConnected;
					found.ConnectedTo = bc.ConnectedTo;
					found.IsGPSConnected = bc.IsGPSConnected;
					found.Battery = bc.Battery;
					found.Radio = bc.Radio;

                    if (IsMobile && (User == null || !User.TotalSilence))
                    {
						_vibrationService.Vibrate();
					}
				}
			});

			MessagingCenter.Subscribe<IWebSocketService, ConfigMode>(this, MessagingCenterService.Items.SwitchMode.ToString(), (obj, config) => {
				var found = Collars.FirstOrDefault(x => x.CollarNumber == config.CollarNumber);
				if (found != null)
				{
					found.IsLost = config.Type == ConfigModeTypes.Emergency;
                    if (!GlobalService.EssentialsUnsupportedPlatforms.Contains(Device.RuntimePlatform) && !GlobalService.EssentialsVibrationUnsupportedPlatforms.Contains(Device.RuntimePlatform))
                    {
                        if (User == null || !User.TotalSilence)
                        {
                            _vibrationService.VibrateLong();
                        }
                    }
				}
			});

			MessagingCenter.Subscribe<IWebSocketService, bool>(this, MessagingCenterService.Items.MissingSubscription.ToString(), (obj, missing) => {
				MissingSubscription = missing;
			});
		}

		public ICommand OpenWebCommand { get; }

		public void ResetWS()
        {
            _loginService.ReValidate(User.Username, User.Password, User.Away, User.TotalSilence, User.Language);
            MessagingCenter.Send<object, string>(this, MessagingCenterService.Items.UpdateLabel.ToString(), AppResources.WebSocketRestartMsg);
        }

        public void ResetBLE()
        {
			if (!GlobalService.BleUnsupportedPlatforms.Contains(Device.RuntimePlatform))
			{
				_bleService.Stop();
				if (!User.Away)
					_bleService.Start();
				MessagingCenter.Send<object, string>(this, MessagingCenterService.Items.UpdateLabel.ToString(), AppResources.BLERestartMsg);
			}
			else { //TODO: only for test WPF
				_usbService.Stop();
				_usbService.Start();
				MessagingCenter.Send<object, string>(this, MessagingCenterService.Items.UpdateLabel.ToString(), AppResources.USBRestartMsg);
			}
        }

        private void LoadBLEStatus()
        {
            if (!GlobalService.BleUnsupportedPlatforms.Contains(Device.RuntimePlatform))
            {
                if (_bleService.IsEnabled())
                BLEStatus = _bleService.IsScanning() ? bleScanningIcon : bleNotScanningIcon;
                else
                    BLEStatus = bleStopIcon;

            }
            else
            {
                BLEStatus = usbIcon;
            }
        }

        private void LoadWebSocketStatus()
        {
            WebSocketStatus = _wsService.HasConnectionOpen() ? wsOpenIcon : wsClosedIcon;
        }

        void ExecuteLoadItemsCommand()
        {
            if (IsBusy)
                return;

            IsBusy = true;

            try
            {
                Bases.Clear();
                var items = _baseDataStore.GetItemsAsync(true);
                foreach (var item in items)
                {
                    Bases.Add(item);
                }

                Collars.Clear();
                var collars = _collarDataStore.GetItemsAsync(true);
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

        bool is_disposed = false;
        protected virtual void Dispose(bool disposing)
        {
            if (!is_disposed) // only dispose once!
            {
                if (disposing)
                {
                    Console.WriteLine("Not in destructor, OK to reference other objects");
                }
                // perform cleanup for this object
                Console.WriteLine("Disposing...");
                MessagingCenter.Unsubscribe<IWebSocketService, bool>(this, MessagingCenterService.Items.WSStatus.ToString());
                MessagingCenter.Unsubscribe<IBaseComService, int>(this, MessagingCenterService.Items.BLEStatus.ToString());
                MessagingCenter.Unsubscribe<IWebSocketService, List<Base>>(this, MessagingCenterService.Items.StoreBases.ToString());
                MessagingCenter.Unsubscribe<IWebSocketService, Base>(this, MessagingCenterService.Items.NewBase.ToString());
                MessagingCenter.Unsubscribe<IWebSocketService, BaseCore>(this, MessagingCenterService.Items.UpdateBaseCore.ToString());
                MessagingCenter.Unsubscribe<IWebSocketService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString());
                MessagingCenter.Unsubscribe<IWebSocketService, int>(this, MessagingCenterService.Items.RemoveBase.ToString());
                MessagingCenter.Unsubscribe<IWebSocketService, List<Collar>>(this, MessagingCenterService.Items.StoreCollars.ToString());
                MessagingCenter.Unsubscribe<IWebSocketService, Collar>(this, MessagingCenterService.Items.NewCollar.ToString());
                MessagingCenter.Unsubscribe<IWebSocketService, CollarCore>(this, MessagingCenterService.Items.UpdateCollarCore.ToString());
                MessagingCenter.Unsubscribe<IWebSocketService, CollarStatus>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString());
                MessagingCenter.Unsubscribe<IWebSocketService, int>(this, MessagingCenterService.Items.RemoveCollar.ToString());
                MessagingCenter.Unsubscribe<IBaseComService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString());
                MessagingCenter.Unsubscribe<IBaseComService, CollarStatus>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString());
                MessagingCenter.Unsubscribe<IWebSocketService, ConfigMode>(this, MessagingCenterService.Items.SwitchMode.ToString());
                MessagingCenter.Unsubscribe<IWebSocketService, bool>(this, MessagingCenterService.Items.MissingSubscription.ToString());

            }
            this.is_disposed = true;
        }

        public new void Dispose()
        {
            base.Dispose(true);
            Dispose(true);
            // tell the GC not to finalize
            GC.SuppressFinalize(this);
        }

        ~ItemsViewModel()
        {
            base.Dispose(false);
            Dispose(false);
        }
    }
}