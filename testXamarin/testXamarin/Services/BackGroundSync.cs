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
		WebSocketService webSocket;

		public BackGroundSync()
		{
			webSocket = new WebSocketService();
		}

		public void Start()
		{
			MessagingCenter.Send<object, string>(this, "UpdateLabel", "Hello from backgroundsync!");

			User u = SharedLoginDataStore.GetCredentials();
			if (!u.Away)
			{
				BLE.Start();
				webSocket.Start();
			}
			else {
				BLE.Stop();
				webSocket.Stop();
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

		public static void UpdateWSSConnected(bool v)
		{
			wssConnected = v;
			BLE.WSSConnected(v);
		}

		public static void UpdateDevicesConnected(Base b)
		{
			Bases.Add(b);
			WebSocketService.SendBaseConnected(b);
		}

		public void UpdateCollarGPS()
		{
			MessagingCenter.Send<object, string>(this, "UpdateCollarGPS", "Collar=1 , Latitude=45.3456, Longitude=-73.98765");
		}
	}
}