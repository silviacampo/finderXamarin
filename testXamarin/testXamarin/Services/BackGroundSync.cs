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
			loginDataStore = App.LoginDataStore;
			baseDataStore = App.BaseDataStore;
			collarDataStore = App.CollarDataStore;
			webSocket = App.WSService;
			bleService = App.BleService;
		}

		public void Start()
		{
			//MessagingCenter.Send<object, string>(this, "UpdateLabel", "Hello from backgroundsync!");

			User u = loginDataStore.GetCredentials();
			if (!u.Away)
			{
				webSocket.Start();
                bleService.Start();
            }
		}

		public void UpdateWSSConnected(bool v)
		{
			wssConnected = v;
			bleService.WSSConnected(v);
		}
		public void UpdateCollarGPS()
		{
			MessagingCenter.Send<object, string>(this, "UpdateCollarGPS", "Collar=1 , Latitude=45.3456, Longitude=-73.98765");
		}

		public void Stop()
		{
			webSocket.StopAsync();
			bleService.Stop();
		}
	}
}