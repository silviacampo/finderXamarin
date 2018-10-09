using System;
using System.Collections.Generic;
using Plugin.BluetoothLE;
using testXamarin.Models;
using Xamarin.Forms;

namespace testXamarin.Services
{
	public class BackGroundSync
	{
		private static bool wssConnected;
		private static List<Base> Bases { get; set; }
		private static List<Collar> Collars { get; set; }
		IWebSocketService webSocket;
		ISharedLoginDataStore loginDataStore;
		IDataStore<Base> baseDataStore;
		IDataStore<Collar> collarDataStore;
		IBLEService bleService;

		public BackGroundSync()
		{
			loginDataStore = new SharedLoginDataStore();
			baseDataStore = new SharedBaseDataStore();
			collarDataStore = new SharedCollarDataStore();
			webSocket = new WebSocketService(loginDataStore, baseDataStore, collarDataStore);
			bleService = new BLEService(baseDataStore, collarDataStore);
		}

		public void Start()
		{
			MessagingCenter.Send<object, string>(this, "UpdateLabel", "Hello from backgroundsync!");

			User u = loginDataStore.GetCredentials();
			if (!u.Away)
			{
				bleService.Start();
				webSocket.Start();
			}
			else {
				bleService.Stop();
				webSocket.StopAsync();
			}
			/*
			MessagingCenter.Send<object, string>(this, "UpdateLabel", "Hello from Android");
			MessagingCenter.Subscribe<object, string>(this, "UpdateLabel", (s, e) =>
			{
				Device.BeginInvokeOnMainThread(() =>
				{
					this.BackgroundServiceLabel.Text = e;

				});
			});
			*/
		}

		public void UpdateWSSConnected(bool v)
		{
			wssConnected = v;
			bleService.WSSConnected(v);
		}

		public void UpdateDevicesConnected(Base b)
		{
			Bases.Add(b);
			webSocket.SendBaseConnected(b);
		}

		public void UpdateCollarGPS()
		{
			MessagingCenter.Send<object, string>(this, "UpdateCollarGPS", "Collar=1 , Latitude=45.3456, Longitude=-73.98765");
		}
	}
}