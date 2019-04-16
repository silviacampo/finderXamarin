using System;
using System.Collections.Generic;
using Plugin.BluetoothLE;
using testXamarin.Models;
using Xamarin.Forms;

namespace testXamarin.Services
{
	public class BackGroundSync
	{
		private static List<Base> Bases { get; set; }
		private static List<Collar> Collars { get; set; }
		private static IWebSocketService webSocket;
		private static ILoginDataStore loginDataStore;
		private static readonly IDataStore<Base> baseDataStore;
		private static readonly IDataStore<Collar> collarDataStore;
		private static IBLEService bleService;
		private static IUSBService usbService;
		private static IDeviceInfoDataStore deviceInfoDataStore;
		private static IDownloadFileService downloadFileService;
		private static IVibrationService vibrationService;
		private static ILogManager logManager;

		static BackGroundSync()
		{
			DIContainer.Initialize();

			loginDataStore = DIContainer.LoginDataStore;
			baseDataStore = DIContainer.BaseDataStore;
			collarDataStore = DIContainer.CollarDataStore;
			deviceInfoDataStore = DIContainer.DeviceInfoDataStore;
			downloadFileService = DIContainer.DownloadFileService;
			vibrationService = DIContainer.VibrationService;
			webSocket = DIContainer.WSService;
			logManager = DIContainer.LogManager;
			if (!GlobalService.BleUnsupportedPlatforms.Contains(Device.RuntimePlatform))
			{
				bleService = DIContainer.BleService;
			}
			if (GlobalService.UBBSupportedPlatforms.Contains(Device.RuntimePlatform))
			{
				usbService = DIContainer.UsbService;
				usbService.LoadServices(baseDataStore, collarDataStore, downloadFileService, logManager);
			}
		}

		public static void Start()
		{
			//MessagingCenter.Send<object, string>(this, "UpdateLabel", "Hello from backgroundsync!");

			User u = loginDataStore.GetCredentials();
			if (u != null && !u.Away)
			{
				webSocket.Start();
			
				if (!GlobalService.BleUnsupportedPlatforms.Contains(Device.RuntimePlatform))
				{
					bleService.Start();
				}
				if (GlobalService.UBBSupportedPlatforms.Contains(Device.RuntimePlatform))
				{
					usbService.Start();
				}
			}
		}

		public static void Stop()
		{
			if (!GlobalService.BleUnsupportedPlatforms.Contains(Device.RuntimePlatform))
			{
				bleService.Stop();
			}
			if (GlobalService.UBBSupportedPlatforms.Contains(Device.RuntimePlatform))
			{
				usbService.Stop();
			}
		}
	}
}