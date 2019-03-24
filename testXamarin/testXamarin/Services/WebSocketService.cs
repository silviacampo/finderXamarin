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
    public partial class WebSocketService : IWebSocketService
    {
        static ClientWebSocket client;
        static CancellationTokenSource cts;
        static string wssurl;
        static string username;
        static bool credentialsChecked;

        static string deviceGuid;

        ILoginDataStore _loginDataStore;
        IDataStore<Base> _baseDataStore;
        IDataStore<Collar> _collarDataStore;
        IDeviceInfoDataStore _deviceInfoDataStore;
        IDownloadFileService _downloadFileService;
        IVibrationService _vibrationService;
        private static ILogger logger;

        static SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

        public WebSocketService(ILoginDataStore loginDataStore, IDataStore<Base> baseDataStore, IDataStore<Collar> collarDataStore, IDeviceInfoDataStore deviceInfoDataStore, IDownloadFileService downloadFileService, IVibrationService vibrationService)
        {
            logger = DependencyService.Get<ILogManager>().GetLog();

            if (client == null)
            {
                logger.Debug("new client web socket");
                client = new ClientWebSocket();

                MessagingCenter.Subscribe<IBaseComService, Models.Packet>(this, MessagingCenterService.Items.Packet.ToString(), (obj, item) =>
                {
                    SendPacket(item);
                });

                MessagingCenter.Subscribe<IBaseComService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), (obj, item) =>
                {
                    SendBaseStatus(item);
                });

                MessagingCenter.Subscribe<IBaseComService, List<string>>(this, MessagingCenterService.Items.BLEDiscoverDevices.ToString(), (obj, item) =>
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
            }
            else
            {
                logger.Debug("reusing client web socket");
            }
            if (cts == null)
            {
                cts = new CancellationTokenSource();
            }
            wssurl = GlobalService.wssURL;
            _loginDataStore = loginDataStore;
            _baseDataStore = baseDataStore;
            _collarDataStore = collarDataStore;
            _deviceInfoDataStore = deviceInfoDataStore;
            _downloadFileService = downloadFileService;
            _vibrationService = vibrationService;

        }

        public bool HasConnectionOpen()
        {
            return client != null && client.State == WebSocketState.Open;
        }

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
            var access = e.NetworkAccess;
            if (access != NetworkAccess.Internet)
            {
                User cred = _loginDataStore.GetCredentials();
                if (cred == null || !cred.TotalSilence)
                {
                    _vibrationService.VibrateLong();
                }

            }
            else
            {
                Task.Run(async () =>
                {
                    await StopAsync();
                    Start();
                });
            }
            logger.Debug("connectivity changed");
        }

        public async Task<bool> OpenConnection(string u, string p)
        {
            deviceGuid = _deviceInfoDataStore.GetId();

            username = u;
            bool result = await ConnectToServerAsync(u, p);
            while (result && !credentialsChecked)
            {
                if (client.State != WebSocketState.Open)
                {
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
                if (cred != null)
                {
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
                await client.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing from client", cts.Token);
                //client.Abort();
                MessagingCenter.Send<object, bool>(this, MessagingCenterService.Items.WSStatus.ToString(), false);
            }
            catch (Exception e)
            {

            }
            finally
            {
                cts.Cancel();
                client.Dispose();
                cts.Dispose();
            }
            client = new ClientWebSocket();
            cts = new CancellationTokenSource();
        }

        async Task<bool> ConnectToServerAsync(string username, string password)
        {
            if (client != null && client.State != WebSocketState.Open && client.State != WebSocketState.Connecting)
            {
                try
                {
                    string url = wssurl + "?u=" + username + "&g=" + deviceGuid;
                    logger.Debug("web socket connect");
                    credentialsChecked = false;
                    await client.ConnectAsync(new Uri(url), cts.Token);
                    SendLogin(password);
                    Console.WriteLine($"Websocket state {client.State}");
                    if (client.State == WebSocketState.Open)
                    {
                        MessagingCenter.Send<object, bool>(this, MessagingCenterService.Items.WSStatus.ToString(), true);
                    }
                    else
                    {
                        MessagingCenter.Send<object, bool>(this, MessagingCenterService.Items.WSStatus.ToString(), false);
                    }
                    await Task.Factory.StartNew(async () =>
                    {
                        await Listen(client);
                    }, cts.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default);
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Websocket error {e.Message}");
                    if (e.Message == "Unable to connect to the remote server") //server down or wrong credentials
                    {
                        MessagingCenter.Send<object, bool>(this, MessagingCenterService.Items.WSStatus.ToString(), false);
                        logger.Debug("wrong credentials or server down");
                        return false;
                    }
                    else if (e.Message == "The WebSocket has already been started.")
                    { //closed
                        MessagingCenter.Send<object, bool>(this, MessagingCenterService.Items.WSStatus.ToString(), false);
                        logger.Debug("new web socket from try catch");
                        client = new ClientWebSocket();
                        return await ConnectToServerAsync(username, password);
                    }
                }
            }
            return client.State == WebSocketState.Open;
        }

        public void ResetDeviceInfo(string u)
        {
            _deviceInfoDataStore.StoreId(string.Empty);
            username = u;
            SendConnectedDeviceInfo();

        }
    }
}
