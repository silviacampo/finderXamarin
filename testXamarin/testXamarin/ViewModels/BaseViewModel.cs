using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using testXamarin.Services;
using testXamarin.Views;
using Xamarin.Forms;

namespace testXamarin.ViewModels
{
	public class BaseViewModel : INotifyPropertyChanged, IDisposable
    {
		bool isBusy = false;
		public bool IsBusy
		{
			get { return isBusy; }
			set { SetProperty(ref isBusy, value); }
		}

		string title = string.Empty;
		public string Title
		{
			get { return title; }
			set { SetProperty(ref title, value); }
		}

		string bleStatus = string.Empty;
		public string BLEStatus
		{
			get { return bleStatus; }
			set { SetProperty(ref bleStatus, value); }
		}

		string webSocketStatus = string.Empty;
		public string WebSocketStatus
		{
			get { return webSocketStatus; }
			set { SetProperty(ref webSocketStatus, value); }
		}

		bool missingSubscription = false;
		public bool MissingSubscription
		{
			get { return missingSubscription; }
			set
			{
				SetProperty(ref missingSubscription, value);
			}
		}

		public BaseViewModel() {	 		
			MessagingCenter.Subscribe<IWebSocketService, bool>(this, MessagingCenterService.Items.DeviceBanned.ToString(), (obj, banned) =>
			{
				if (banned) {
                    Device.BeginInvokeOnMainThread(() => {
                        Application.Current.MainPage = new NavigationPage(new LoginPage());
                    });                    
				}
			});
		}

		protected bool SetProperty<T>(ref T backingStore, T value,
            [CallerMemberName]string propertyName = "",
            Action onChanged = null)
        {
            if (EqualityComparer<T>.Default.Equals(backingStore, value))
                return false;

            backingStore = value;
            onChanged?.Invoke();
            OnPropertyChanged(propertyName);
            return true;
        }

        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            var changed = PropertyChanged;
            if (changed == null)
                return;

            changed.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion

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
                MessagingCenter.Unsubscribe<IWebSocketService, bool>(this, MessagingCenterService.Items.DeviceBanned.ToString());
            }
            this.is_disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            // tell the GC not to finalize
            GC.SuppressFinalize(this);
        }

        ~BaseViewModel()
        {
            Dispose(false);
        }
    }
}
