using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;
using testXamarin.Models;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace testXamarin.Services
{
	public partial class WebSocketService : IWebSocketService, IDisposable
    {
		static ClientWebSocket client;
		static CancellationTokenSource cts;
		static string wssurl;
		static string username;
		static bool credentialsChecked;
		private const string RemotePartyClosedExceptionMessage = "The remote party closed the WebSocket connection without completing the close handshake.";

		static string deviceGuid;

		ILoginDataStore _loginDataStore;
		IDataStore<Base> _baseDataStore;
		IDataStore<Collar> _collarDataStore;
		IDeviceInfoDataStore _deviceInfoDataStore;
		IDownloadFileService _downloadFileService;
		IVibrationService _vibrationService;
		private static ILogger logger;

		static SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);
		private int WebSocketWaitRetry = GlobalService.WebSocketWaitRetry;

		private ClientWebSocket CreateClientWebSocket() {
			return new ClientWebSocket() { Options = { KeepAliveInterval = TimeSpan.FromSeconds(120) } }; ;
		}

		public WebSocketService(ILoginDataStore loginDataStore, IDataStore<Base> baseDataStore, IDataStore<Collar> collarDataStore, IDeviceInfoDataStore deviceInfoDataStore, IDownloadFileService downloadFileService, IVibrationService vibrationService, ILogManager logManager)
		{
			wssurl = GlobalService.wssURL;
			_loginDataStore = loginDataStore;
			_baseDataStore = baseDataStore;
			_collarDataStore = collarDataStore;
			_deviceInfoDataStore = deviceInfoDataStore;
			_downloadFileService = downloadFileService;
			_vibrationService = vibrationService;
			logger = logManager.GetLog();

			if (client == null)
			{
				logger.Debug("new client web socket");
				client = CreateClientWebSocket();

				#region Subscribe to MessagingCenter
				MessagingCenter.Subscribe<IBaseComService, Models.Packet>(this, MessagingCenterService.Items.Packet.ToString(), (obj, item) =>
				{
					SendPacket(item);
				});
				MessagingCenter.Subscribe<IBaseComService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), (obj, item) =>
				{
					SendBaseStatus(item);
				});
				MessagingCenter.Subscribe<IBaseComService, List<uint>>(this, MessagingCenterService.Items.BLEDiscoverDevices.ToString(), (obj, item) =>
				{
					SendDiscoverBases(item);
				});
				MessagingCenter.Subscribe<IBaseComService, CollarStatus>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString(), (s, item) =>
				{
					SendCollarStatus(item);
				});
				MessagingCenter.Subscribe<IBaseComService, GPSPoint>(this, MessagingCenterService.Items.UpdateCollarGPS.ToString(), (s, item) =>
				{
					SendCollarGPS(item);
				});
				#endregion
			}
			else
			{
				logger.Debug("reusing client web socket");
			}

			if (cts == null)
			{
				cts = new CancellationTokenSource();
			}
		}

		public bool HasConnectionOpen()
		{
			return client != null && (client.State == WebSocketState.Open || client.State == WebSocketState.Connecting);
		}

		#region Xamarin Essentials only
		public bool HasNetworkAccess()
		{
			return Connectivity.NetworkAccess == NetworkAccess.Internet;
		}

		public void StartCheckingConnectivity()
		{
			Connectivity.ConnectivityChanged += Connectivity_ConnectivityChangedAsync;
		}

		public void StopCheckingConnectivity()
		{
			Connectivity.ConnectivityChanged -= Connectivity_ConnectivityChangedAsync;
		}

		private void Connectivity_ConnectivityChangedAsync(object sender, ConnectivityChangedEventArgs e)
		{
			logger.Debug("Xamarin Essentials Connectivity changed");
			var access = e.NetworkAccess;
			if (access != NetworkAccess.Internet)
			{
				logger.Debug("Xamarin Essentials looses connectivity");
				User cred = _loginDataStore.GetCredentials();
				if (cred == null || !cred.TotalSilence)
				{
					_vibrationService.VibrateLong();
				}
				MessagingCenter.Send<IWebSocketService, bool>(this, MessagingCenterService.Items.WSStatus.ToString(), false);
			}
			else
			{
				logger.Debug("Xamarin Essentials gains connectivity");
				Task.Run(async () =>
				{
					await StopAsync();
					Start();
				});
				MessagingCenter.Send<IWebSocketService, bool>(this, MessagingCenterService.Items.WSStatus.ToString(), true);
			}			
		}
		#endregion

		public async Task<bool> OpenConnection(string u, string p)
		{
			deviceGuid = _deviceInfoDataStore.GetId();

			username = u;
			bool result = await ConnectToServerAsync(u, p);
			while (result && !credentialsChecked) {
					if (client.State != WebSocketState.Open) {
						result = false;
					}
			}
			return result;
		}

		public void Start()
		{
			if (!HasConnectionOpen())
			{
				User cred = _loginDataStore.GetCredentials();
				var username = string.Empty;
				var password = string.Empty;
				if (cred != null) {
					username = cred.Username;
					password = cred.Password;
				}

				if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
				{
					return;
				}
				var result = Task.Run(() => OpenConnection(username, password).Result).Result;
			}
		}

		public async Task StopAsync()
		{
			try
			{
				MessagingCenter.Send<IWebSocketService, bool>(this, MessagingCenterService.Items.WSStatus.ToString(), false);
				await client.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing from client", cts.Token);
			}
			catch (Exception e)
			{
				logger.Error("WebSocketService - StopAsync: " + e.Message);
			}
			finally
			{			
				//client.Dispose();
				cts.Dispose();

				client = CreateClientWebSocket();
				cts = new CancellationTokenSource();
			}
		}

		async Task<bool> ConnectToServerAsync(string username, string password)
		{
			if (!HasConnectionOpen())
			{
				try
				{
					string url = wssurl + "?u=" + username + "&g=" + deviceGuid;
					logger.Debug("web socket connect");
					credentialsChecked = false;
                    await client.ConnectAsync(new Uri(url), cts.Token);
					SendLogin(password);
					logger.Debug($"Websocket state {client.State}");
					if (HasConnectionOpen())
					{
						MessagingCenter.Send<IWebSocketService, bool>(this, MessagingCenterService.Items.WSStatus.ToString(), true);
					}
					else
					{
						MessagingCenter.Send<IWebSocketService, bool>(this, MessagingCenterService.Items.WSStatus.ToString(), false);
					}
					await Task.Factory.StartNew(async () =>
					{
						await Listen();
					}, cts.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default);
				}
				catch (Exception e)
				{
					logger.Error("WebSocketService - ConnectToServerAsync:" + e.Message);
                    //closed
                    if (!HasConnectionOpen())
					{
						logger.Error($"WebSocketService - ConnectToServerAsync: web socket closed");
						MessagingCenter.Send<IWebSocketService, bool>(this, MessagingCenterService.Items.WSStatus.ToString(), false);
						RetryConnection();
					}
					return false;
				}
			}
			return client.State == WebSocketState.Open;
		}

		private void RetryConnection() {
			//retry to connect for the phones with internet and the desktops with credentials but not connection
			if ((GlobalService.EssentialsUnsupportedPlatforms.Contains(Device.RuntimePlatform) || HasNetworkAccess()) &&
				!HasConnectionOpen())
			{
                    Device.StartTimer(TimeSpan.FromSeconds(WebSocketWaitRetry), loop);
                    bool loop()
                    {
                        logger.Debug($"Reconnecting - Websocket state {client.State}");
                        client = CreateClientWebSocket();
                        Start();
                        return (GlobalService.EssentialsUnsupportedPlatforms.Contains(Device.RuntimePlatform) || HasNetworkAccess()) && !HasConnectionOpen();
                    }
			}
		}

		public void ResetDeviceInfo(string u)
		{
			_deviceInfoDataStore.StoreId(string.Empty);
			username = u;
			SendConnectedDeviceInfo();

		}

		public bool IsOffline()
		{
			return !GlobalService.EssentialsUnsupportedPlatforms.Contains(Device.RuntimePlatform) && !HasNetworkAccess();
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
                MessagingCenter.Unsubscribe<IBaseComService, Models.Packet>(this, MessagingCenterService.Items.Packet.ToString());
                MessagingCenter.Unsubscribe<IBaseComService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString());
                MessagingCenter.Unsubscribe<IBaseComService, List<uint>>(this, MessagingCenterService.Items.BLEDiscoverDevices.ToString());
                MessagingCenter.Unsubscribe<IBaseComService, CollarStatus>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString());
                MessagingCenter.Unsubscribe<IBaseComService, GPSPoint>(this, MessagingCenterService.Items.UpdateCollarGPS.ToString());                
            }
            this.is_disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            // tell the GC not to finalize
            GC.SuppressFinalize(this);
        }

        ~WebSocketService()
        {
            Dispose(false);
        }
    }
}
