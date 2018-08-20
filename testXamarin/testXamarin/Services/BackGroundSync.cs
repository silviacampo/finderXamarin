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

		public static void Start()
		{
			BLE.Start();
			WebSocketService.Start();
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
	}
}