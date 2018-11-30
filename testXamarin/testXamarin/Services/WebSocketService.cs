using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using testXamarin.Models;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace testXamarin.Services
{
	public class WebSocketService : IWebSocketService
	{
		static ClientWebSocket client;
		static CancellationTokenSource cts;
		static string wssurl;
		static string username;

		static string deviceGuid;

		ILoginDataStore _loginDataStore;
		IDataStore<Base> _baseDataStore;
		IDataStore<Collar> _collarDataStore;
		IDeviceInfoDataStore _deviceInfoDataStore;
		private static ILogger logger = DependencyService.Get<ILogManager>().GetLog();

		static SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

		public WebSocketService(ILoginDataStore loginDataStore, IDataStore<Base> baseDataStore, IDataStore<Collar> collarDataStore, IDeviceInfoDataStore deviceInfoDataStore)
		{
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

		}

		private void SendPacket(Models.Packet item)
		{
			if (!string.IsNullOrEmpty(username))
			{
				var msg = new WSMessage
				{
					MessagDateTime = DateTime.Now,
					Type = WSMessageType.Packet,
					Text = JsonConvert.SerializeObject(item),
					UserId = username
				};

				string serialisedMessage = JsonConvert.SerializeObject(msg);
				logger.Debug("send packet");
				SendMessageAsync(serialisedMessage);
			}
			else
			{
				//show an error
			}
		}

		public void SendCollarGPS(GPSPoint item)
		{
			if (!string.IsNullOrEmpty(username))
			{
				var msg = new WSMessage
				{
					MessagDateTime = DateTime.Now,
					Type = WSMessageType.TrackingInfo,
					Text = JsonConvert.SerializeObject(item),
					UserId = username
				};

				string serialisedMessage = JsonConvert.SerializeObject(msg);
				logger.Debug("send gps point");
				SendMessageAsync(serialisedMessage);
			}
			else
			{
				//show an error
			}
		}

		private void SendCollarStatus(CollarStatus item)
		{
			if (!string.IsNullOrEmpty(username))
			{
				var msg = new WSMessage
				{
					MessagDateTime = DateTime.Now,
					Type = WSMessageType.CollarStatus,
					Text = JsonConvert.SerializeObject(item),
					UserId = username
				};

				string serialisedMessage = JsonConvert.SerializeObject(msg);
				logger.Debug("send collar status");
				SendMessageAsync(serialisedMessage);
			}
			else
			{
				//show an error
			}
		}

		private void SendDiscoverBases(List<string> bases)
		{
			if (!string.IsNullOrEmpty(username))
			{
				var msg = new WSMessage
				{
					MessagDateTime = DateTime.Now,
					Type = WSMessageType.DiscoverBases,
					Text = JsonConvert.SerializeObject(bases),
					UserId = username
				};

				string serialisedMessage = JsonConvert.SerializeObject(msg);
				logger.Debug("send discover bases");
				SendMessageAsync(serialisedMessage);
			}
			else
			{
				//show an error
			}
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
				VibrationService.VibrateLong();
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

			return result;
		}

		public void SendBaseStatus(BaseStatus b)
		{
			if (!string.IsNullOrEmpty(username))
			{
				var msg = new WSMessage
				{
					MessagDateTime = DateTime.Now,
					Type = WSMessageType.BaseStatus,
					Text = JsonConvert.SerializeObject(b),
					UserId = username
				};

				string serialisedMessage = JsonConvert.SerializeObject(msg);
				logger.Debug("send base connected");
				SendMessageAsync(serialisedMessage);
			}
			else
			{
				//show an error
			}
		}

		public void SendCollarConnected(Collar c)
		{
			if (!string.IsNullOrEmpty(username))
			{
				var msg = new WSMessage
				{
					MessagDateTime = DateTime.Now,
					Type = WSMessageType.Collar,
					Text = JsonConvert.SerializeObject(c),
					UserId = username
				};

				string serialisedMessage = JsonConvert.SerializeObject(msg);
				logger.Debug("send collar connected");
				SendMessageAsync(serialisedMessage);
			}
			else
			{
				//show an error
			}
		}

		public void SendConnectedDeviceInfo()
		{
			if (!string.IsNullOrEmpty(username))
			{
				string type = string.Empty;
				try
				{
					type = Device.Idiom.ToString();
				}
				catch (Exception e)
				{
					logger.Info(e.Message);
				}
				string name, model, manufacturer, osversion;
				if (!GlobalService.EssentialsUnsupportedPlatforms.Contains(Device.RuntimePlatform))
				{
					name = DeviceInfo.Name;
					model = DeviceInfo.Model;
					manufacturer = DeviceInfo.Manufacturer;
					osversion = DeviceInfo.VersionString;
				}
				else
				{
					name = Environment.MachineName;
					model = "";
					manufacturer = "";
					osversion = Environment.OSVersion.ToString();
				}

				ConnectedDevice d = new ConnectedDevice
				{
					Type = type,
					Platform = Device.RuntimePlatform,
					Name = name,
					Model = model,
					Manufacturer = manufacturer,
					OSVersion = osversion
				};

				var msg = new WSMessage
				{
					MessagDateTime = DateTime.Now,
					Type = WSMessageType.DeviceInfo,
					Text = JsonConvert.SerializeObject(d),
					UserId = username
				};

				string serialisedMessage = JsonConvert.SerializeObject(msg);
				logger.Debug("send device info");
				SendMessageAsync(serialisedMessage);
			}
			else
			{
				//show an error
			}
		}

		public void Start()
		{
			if (!HasConnectionOpen())
			{
				User cred = _loginDataStore.GetCredentials();
				var username = cred.Username;
				var password = cred.Password;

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
					string url = wssurl + "?u=" + username + "&p=" + password + "&g=" + deviceGuid;
					logger.Debug("web socket connect");
					await client.ConnectAsync(new Uri(url), cts.Token);
					Console.WriteLine($"Websocket state {client.State}");
					if (client.State == WebSocketState.Open)
					{
						MessagingCenter.Send<object, bool>(this, MessagingCenterService.Items.WSStatus.ToString(), true);
					}
					else
					{
						MessagingCenter.Send<object, bool>(this, MessagingCenterService.Items.WSStatus.ToString(), false);
					}
					//BackGroundSync.UpdateWSSConnected(client.State == WebSocketState.Open);
					if (deviceGuid == string.Empty)
					{
						SendConnectedDeviceInfo();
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

		private async Task Listen(ClientWebSocket client)
		{
			try
			{
				while (true)
				{
					WebSocketReceiveResult result;
					var message = new ArraySegment<byte>(new byte[4096]);
					do
					{
						try
						{
							result = await client.ReceiveAsync(message, cts.Token);
							if (result.MessageType == WebSocketMessageType.Close)
							{
								Console.WriteLine($"Websocket state {client.State}");
								if (!GlobalService.EssentialsUnsupportedPlatforms.Contains(Device.RuntimePlatform) ||HasNetworkAccess())
								{
									MessagingCenter.Send<object, bool>(this, MessagingCenterService.Items.WSStatus.ToString(), false);
									client = new ClientWebSocket();
									await client.ConnectAsync(new Uri(wssurl), cts.Token);
									Console.WriteLine($"Reconnecting - Websocket state {client.State}");
								}

								return;
							}
						}
						catch (WebSocketException e)
						{
							Console.WriteLine($"Websocket state {client.State}");
							//BackGroundSync.UpdateWSSConnected(client.State == WebSocketState.Open);
							if (!GlobalService.EssentialsUnsupportedPlatforms.Contains(Device.RuntimePlatform) || HasNetworkAccess())
							{
								client = new ClientWebSocket();
								await client.ConnectAsync(new Uri(wssurl), cts.Token);
								Console.WriteLine($"Reconnecting - Websocket state {client.State}");
							}

							return;
						}

						var messageBytes = message.Skip(message.Offset).Take(result.Count).ToArray();
						string serialisedMessage = Encoding.UTF8.GetString(messageBytes);
						Console.WriteLine($"Received: {serialisedMessage}");
						try
						{
							var msg = JsonConvert.DeserializeObject<WSMessage>(serialisedMessage);
							if (msg.Type == WSMessageType.Bases)
							{ //initialization list from website
								_baseDataStore.StoreItems(msg.Text);
								MessagingCenter.Send<IWebSocketService, List<Base>>(this, MessagingCenterService.Items.StoreBases.ToString(), JsonConvert.DeserializeObject<List<Base>>(msg.Text));
							}
							else if (msg.Type == WSMessageType.Base)
							{ //add base in website
								_baseDataStore.InsertItem(msg.Text);
								MessagingCenter.Send<IWebSocketService, Base>(this, MessagingCenterService.Items.NewBase.ToString(), JsonConvert.DeserializeObject<Base>(msg.Text));
							}
							else if (msg.Type == WSMessageType.BaseCore) //edit base in website
							{
								_baseDataStore.UpdateItemCore(msg.Text);
								MessagingCenter.Send<IWebSocketService, BaseCore>(this, MessagingCenterService.Items.UpdateBaseCore.ToString(), JsonConvert.DeserializeObject<BaseCore>(msg.Text));
							}
							else if (msg.Type == WSMessageType.BaseStatus) //base connected to other device
							{
								_baseDataStore.UpdateItemStatus(msg.Text);
								MessagingCenter.Send<IWebSocketService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), JsonConvert.DeserializeObject<BaseStatus>(msg.Text));
							}
							else if (msg.Type == WSMessageType.DeletedBase) //base deleted
							{
								_baseDataStore.RemoveItem(int.Parse(msg.Text));
								MessagingCenter.Send<IWebSocketService, int>(this, MessagingCenterService.Items.RemoveBase.ToString(), int.Parse(msg.Text));
							}
							else if (msg.Type == WSMessageType.Collars)
							{ //initialization list from website
								_collarDataStore.StoreItems(msg.Text);
								MessagingCenter.Send<IWebSocketService, List<Collar>>(this, MessagingCenterService.Items.StoreCollars.ToString(), JsonConvert.DeserializeObject<List<Collar>>(msg.Text));
							}
							else if (msg.Type == WSMessageType.Collar)
							{  //add collar in website
								_collarDataStore.InsertItem(msg.Text);
								MessagingCenter.Send<IWebSocketService, Collar>(this, MessagingCenterService.Items.NewCollar.ToString(), JsonConvert.DeserializeObject<Collar>(msg.Text));
							}
							else if (msg.Type == WSMessageType.CollarCore) //edit collar in website
							{
								_collarDataStore.UpdateItemCore(msg.Text);
								MessagingCenter.Send<IWebSocketService, CollarCore>(this, MessagingCenterService.Items.UpdateCollarCore.ToString(), JsonConvert.DeserializeObject<CollarCore>(msg.Text));
							}
							else if (msg.Type == WSMessageType.CollarStatus) //collar connected to other device
							{
								try
								{
									_collarDataStore.UpdateItemStatus(msg.Text);
									MessagingCenter.Send<IWebSocketService, CollarStatus>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString(), JsonConvert.DeserializeObject<CollarStatus>(msg.Text));

								}
								catch (Exception e)
								{
									logger.Error(e.Message);
								}
							}
							else if (msg.Type == WSMessageType.DeletedCollar) //collar deleted
							{
								_collarDataStore.RemoveItem(int.Parse(msg.Text));
								MessagingCenter.Send<IWebSocketService, int>(this, MessagingCenterService.Items.RemoveCollar.ToString(), int.Parse(msg.Text));
							}
							else if (msg.Type == WSMessageType.DeviceInfo)
							{
								deviceGuid = msg.Text;
								_deviceInfoDataStore.StoreId(deviceGuid);
							}
							else if (msg.Type == WSMessageType.DeviceBanned)
							{
								string DevId = msg.Text;
								_baseDataStore.RemoveItems();
								_collarDataStore.RemoveItems();
								_loginDataStore.RemoveCredentials();
							}
							else if (msg.Type == WSMessageType.DownloadFile) {
								//todo : test
								string serverurl = msg.Text;
								SharedDownloadFileService s = new SharedDownloadFileService();
								string path = s.DownloadFile(serverurl);
								MessagingCenter.Send<IWebSocketService, string>(this, MessagingCenterService.Items.DownloadFile.ToString(), path);
							}

						}
						catch (Exception ex)
						{
							Console.WriteLine($"Invalide message format. {ex.Message}");
						}

						Console.WriteLine($"End of message: {result.EndOfMessage}");
					} while (!result.EndOfMessage);
				}
			}
			catch (Exception e)
			{
				logger.Error("Listen: " + e);
			}
		}

		public async void SendMessageAsync(string message)
		{
			string serialisedMessage = message;

			byte[] byteMessage = Encoding.UTF8.GetBytes(serialisedMessage);
			var segment = new ArraySegment<byte>(byteMessage);
			Console.WriteLine($"Websocket state {client.State}");
			await _semaphore.WaitAsync();
			try
			{
				await client.SendAsync(segment, WebSocketMessageType.Text, true, cts.Token);
			}
			finally
			{
				_semaphore.Release();
			}
			Console.WriteLine($"Message sent");
		}

		public void ResetDeviceInfo(string u)
		{
			_deviceInfoDataStore.StoreId(string.Empty);
			username = u;
			SendConnectedDeviceInfo();

		}
	}
}
