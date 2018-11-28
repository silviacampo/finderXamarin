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
		private static IWebSocketService webSocket;
		private static ILoginDataStore loginDataStore;
		private static readonly IDataStore<Base> baseDataStore;
		private static readonly IDataStore<Collar> collarDataStore;
		private static IBLEService bleService;

		static BackGroundSync()
		{
			DIContainer.Initialize();

			loginDataStore = DIContainer.LoginDataStore;
			baseDataStore = DIContainer.BaseDataStore;
			collarDataStore = DIContainer.CollarDataStore;
			webSocket = DIContainer.WSService;
			bleService = DIContainer.BleService;
		}

		public static void Start()
		{
			//MessagingCenter.Send<object, string>(this, "UpdateLabel", "Hello from backgroundsync!");

			User u = loginDataStore.GetCredentials();
			if (!u.Away)
			{
				webSocket.Start();
                bleService.Start();
            }
		}

		public static void UpdateWSSConnected(bool v)
		{
			wssConnected = v;
			bleService.WSSConnected(v);
		}
		public static void UpdateCollarGPS()
		{
			//MessagingCenter.Send<object, string>(this, "UpdateCollarGPS", "Collar=1 , Latitude=45.3456, Longitude=-73.98765");
		}

		public static void Stop()
		{
			//webSocket.StopAsync();
			bleService.Stop();
		}
	}
}