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
	public class WebSocketService
	{
		static readonly ClientWebSocket client;
		static readonly CancellationTokenSource cts;
		const string wssurl = "wss://albums.silviacampo.com/wsphotoalbum/wsAlbums";
		static string username;

		static WebSocketService()
		{
			client = new ClientWebSocket();
			cts = new CancellationTokenSource();
		}


		public static bool ConnectionOpen()
		{
			return client != null && client.State == WebSocketState.Open;
		}

		public static bool HasNetworkAccess()
		{
			return Connectivity.NetworkAccess == NetworkAccess.Internet;
		}

		public static void StartCheckingConnectivity() {
			Connectivity.ConnectivityChanged += Connectivity_ConnectivityChanged;
		}

		public static void StopCheckingConnectivity()
		{
			Connectivity.ConnectivityChanged -= Connectivity_ConnectivityChanged;
		}

		private static void Connectivity_ConnectivityChanged(object sender, ConnectivityChangedEventArgs e)
		{
			var access = e.NetworkAccess;
			if (access != NetworkAccess.Internet)
			{
				VibrationService.VibrateLong();
			}
		}

		public async Task<bool> OpenConnection(string u, string p)
		{
			string hwGuid = SharedDeviceInfoDataStore.GetId();

			username = u;
			await ConnectToServerAsync(u, p, hwGuid);

			return ConnectionOpen();
		}

		public static void SendBaseConnected(Base b)
		{
			if (!string.IsNullOrEmpty(username))
			{
				var msg = new WSMessage
				{
					MessagDateTime = DateTime.Now,
					Type = WSMessageType.Base,
					Text = JsonConvert.SerializeObject(b),
					UserId = username
				};

				string serialisedMessage = JsonConvert.SerializeObject(msg);
				SendMessageAsync(serialisedMessage);
			}
			else {
				//show an error
			}
		}

		public static void SendCollarConnected(Collar c)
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
				SendMessageAsync(serialisedMessage);
			}
			else
			{
				//show an error
			}
		}

		public static void SendConnectedDeviceInfo()
		{
			if (!string.IsNullOrEmpty(username))
			{
				ConnectedDevice d = new ConnectedDevice
				{
					Type = DeviceInfo.Idiom,
					Platform = DeviceInfo.Platform,
					Name = DeviceInfo.Name,
					Model = DeviceInfo.Model,
					Manufacturer = DeviceInfo.Manufacturer,
					OSVersion = DeviceInfo.VersionString
				};

				var msg = new WSMessage
				{
					MessagDateTime = DateTime.Now,
					Type = WSMessageType.DeviceInfo,
					Text = JsonConvert.SerializeObject(d),
					UserId = username
				};

				string serialisedMessage = JsonConvert.SerializeObject(msg);
				SendMessageAsync(serialisedMessage);
			}
			else
			{
				//show an error
			}
		}

		public void Start()
		{
			if (!ConnectionOpen())
			{
				User cred =SharedLoginDataStore.GetCredentials();
				var username = cred.Username;
				var password = cred.Password;

				if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
				{
					return;
				}
				var result = Task.Run(() => OpenConnection(username, password).Result).Result;
			}
		}

		public void Stop() {
			//Todo not working, check disconnected in the website client
			//client.CloseAsync(WebSocketCloseStatus.Empty, null, cts.Token);
			//client.Dispose();
		}

		async Task<bool> ConnectToServerAsync(string username, string password,string hwGuid)
		{
			if (client != null && client.State != WebSocketState.Open && client.State != WebSocketState.Connecting)
			{
				// Todo: remove
				username = "system";password = "123456";
				string url = wssurl + "?u="+ username+"&p="+password+"&g=" + hwGuid;

				await client.ConnectAsync(new Uri(url), cts.Token);
				Console.WriteLine($"Websocket state {client.State}");
				BackGroundSync.UpdateWSSConnected(client.State == WebSocketState.Open);
				if (hwGuid == string.Empty)
				{
					SendConnectedDeviceInfo();
				}
				await Task.Factory.StartNew(async () =>
				{
					while (true)
					{
						WebSocketReceiveResult result;
						var message = new ArraySegment<byte>(new byte[4096]);
						do
						{
							result = await client.ReceiveAsync(message, cts.Token);

							if (result.MessageType == WebSocketMessageType.Close)
							{
								//to test , how??
								Console.WriteLine($"Websocket state {client.State}");
								BackGroundSync.UpdateWSSConnected(client.State == WebSocketState.Open);
								if (HasNetworkAccess())
								{
									await client.ConnectAsync(new Uri(wssurl), cts.Token);
									Console.WriteLine($"Reconnecting - Websocket state {client.State}");
								}
								return; 
							}
							var messageBytes = message.Skip(message.Offset).Take(result.Count).ToArray();
							string serialisedMessage = Encoding.UTF8.GetString(messageBytes);
							Console.WriteLine($"Received: {serialisedMessage}");
                            if (serialisedMessage == "{\"success\":\"true\"}")
                            {
                                //BaseCore bc = new BaseCore();
                                //bc.BaseNumber = 1;
                                //bc.Name = "Sweet Home";
                                //WSMessage msg = new WSMessage();
                                //msg.Text = JsonConvert.SerializeObject(bc);
                                //msg.Type = WSMessageType.BaseCore;
                                //serialisedMessage = JsonConvert.SerializeObject(msg);

                                CollarCore cc = new CollarCore();
                                cc.CollarNumber = 1;
                                cc.Name = "Pepa";
                                WSMessage msg1 = new WSMessage();
                                msg1.Text = JsonConvert.SerializeObject(cc);
                                msg1.Type = WSMessageType.CollarCore;
                                serialisedMessage = JsonConvert.SerializeObject(msg1);
                            }

                            try
							{
								var msg = JsonConvert.DeserializeObject<WSMessage>(serialisedMessage);
								if (msg.Type == WSMessageType.Bases) { //initialization list from website
									SharedBaseDataStore.StoreBases(msg.Text);
									MessagingCenter.Send(this, MessagingCenterService.Items.StoreBases.ToString(), JsonConvert.DeserializeObject<List<Base>>(msg.Text));
								}
								else if (msg.Type == WSMessageType.Base) { //add base in website
									SharedBaseDataStore.InsertBase(msg.Text);
									MessagingCenter.Send(this, MessagingCenterService.Items.NewBase.ToString(), JsonConvert.DeserializeObject<Base>(msg.Text));
								}
								else if (msg.Type == WSMessageType.BaseCore) //edit base in website
								{
									SharedBaseDataStore.UpdateBaseCore(msg.Text);
									MessagingCenter.Send(this, MessagingCenterService.Items.UpdateBaseCore.ToString(), JsonConvert.DeserializeObject<BaseCore>(msg.Text));
								}
								else if (msg.Type == WSMessageType.BaseStatus) //base connected to other device
								{
									SharedBaseDataStore.UpdateBaseStatus(msg.Text);
									MessagingCenter.Send(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), JsonConvert.DeserializeObject<BaseStatus>(msg.Text));
								}
								else if (msg.Type == WSMessageType.Collars)	{ //initialization list from website
									SharedCollarDataStore.StoreCollars(msg.Text);
									MessagingCenter.Send(this, MessagingCenterService.Items.StoreCollars.ToString(), JsonConvert.DeserializeObject<List<Collar>>(msg.Text));
								}
								else if (msg.Type == WSMessageType.Collar)	{  //add collar in website
									SharedCollarDataStore.InsertCollar(msg.Text);
									MessagingCenter.Send(this, MessagingCenterService.Items.UpdateLocalGPS.ToString(), JsonConvert.DeserializeObject<Collar>(msg.Text));
								}
								else if (msg.Type == WSMessageType.CollarCore) //edit collar in website
								{
									SharedCollarDataStore.UpdateCollarCore(msg.Text);
									MessagingCenter.Send(this, MessagingCenterService.Items.UpdateCollarCore.ToString(), JsonConvert.DeserializeObject<CollarCore>(msg.Text));
								}
								else if (msg.Type == WSMessageType.CollarStatus) //collar connected to other device
								{
									SharedCollarDataStore.UpdateCollarStatus(msg.Text);
									MessagingCenter.Send(this, MessagingCenterService.Items.UpdateCollarStatus.ToString(), JsonConvert.DeserializeObject<CollarStatus>(msg.Text));
								}
								else if (msg.Type == WSMessageType.DeviceInfo)
								{
									string DevId = JsonConvert.DeserializeObject<ConnectedDevice>(msg.Text).DeviceId;
									SharedDeviceInfoDataStore.StoreId(DevId);
								}

							}
							catch (Exception ex)
							{
								Console.WriteLine($"Invalide message format. {ex.Message}");
							}

							Console.WriteLine($"End of message: {result.EndOfMessage}");
						} while (!result.EndOfMessage);
					}
				}, cts.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default);
			}
			return client.State == WebSocketState.Open;
		}

		public static async void SendMessageAsync(string message)
		{
			string serialisedMessage = message; 

			var byteMessage = Encoding.UTF8.GetBytes(serialisedMessage);
			var segmnet = new ArraySegment<byte>(byteMessage);
			Console.WriteLine($"Websocket state {client.State}");
			await client.SendAsync(segmnet, WebSocketMessageType.Text, true, cts.Token);
			Console.WriteLine($"Message sent");
		}
	}
}
