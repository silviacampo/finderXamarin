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


		public static async Task<bool> OpenConnection(string u, string p)
		{
			var hwGuid = Preferences.Get(PreferencesService.Items.hardwareGuid.ToString(), String.Empty);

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

		public static void Start()
		{
			if (!ConnectionOpen())
			{
				var username = Preferences.Get(PreferencesService.Items.username.ToString(), String.Empty);
				var password = Preferences.Get(PreferencesService.Items.password.ToString(), String.Empty);

				if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
				{
					return;
				}
				var result = Task.Run(() => OpenConnection(username, password).Result).Result;
			}
		}

		static async Task<bool> ConnectToServerAsync(string username, string password,string hwGuid)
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
							//
							if (result.MessageType == WebSocketMessageType.Close)
							{
								//to test , how??
								Console.WriteLine($"Websocket state {client.State}");
								BackGroundSync.UpdateWSSConnected(client.State == WebSocketState.Open);
								if (HasNetworkAccess())
								{
									await client.ConnectAsync(new Uri(wssurl), cts.Token);
									Console.WriteLine($"Websocket state {client.State}");
								}
								return; 
							}
							var messageBytes = message.Skip(message.Offset).Take(result.Count).ToArray();
							string serialisedMessae = Encoding.UTF8.GetString(messageBytes);
							Console.WriteLine($"Received: {serialisedMessae}");

							var mockItems = new List<Base>
			{
				new Base { BaseId = Guid.NewGuid().ToString(), Name="Bluegiga CR Demo", IsConnected= true, IsPlugged = true, IsCharging = true, Battery=80, HasBattery = true, Radio=50, Text = "First item", Description="This is an item description." },
				new Base { BaseId = Guid.NewGuid().ToString(), Name="[TV] Samsung 7 Series (55) 2", IsConnected= false, IsPlugged = false, IsCharging = false, Battery=0, HasBattery = true, Radio=80, Text = "Second item", Description="This is an item description." },
            };
							string serialisedText = JsonConvert.SerializeObject(mockItems);
							SharedBaseDataStore.StoreBases(serialisedText);

							var mockCollars = new List<Collar>
			{
				new Collar { CollarId = Guid.NewGuid().ToString(), Name="Peppa", IsConnected= true, IsGPSConnected= false, Battery=100, Radio=90, Description="This is an item description." },
				new Collar { CollarId = Guid.NewGuid().ToString(), Name="Hunter", IsConnected= false, IsGPSConnected = true,  Battery=50, Radio=20, Description="This is an item description." },
            };
							string serialisedText2 = JsonConvert.SerializeObject(mockCollars);
							SharedCollarDataStore.StoreCollars(serialisedText2);
							try
							{
								var msg = JsonConvert.DeserializeObject<WSMessage>(serialisedMessae);
								if (msg.Type == WSMessageType.Bases) {
									SharedBaseDataStore.StoreBases(msg.Text);
								}
								else if (msg.Type == WSMessageType.Collars)
								{
									SharedCollarDataStore.StoreCollars(msg.Text);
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

		//public Command SendMessage => sendMessageCommand ??
		//(sendMessageCommand = new Command<string>(SendMessageAsync, CanSendMessage));

		public static async void SendMessageAsync(string message)
		{
			//var msg = new WebSocketMessage
			//{
			//	MessagDateTime = DateTime.Now,
			//	Text = message,
			//	UserId = "Me"
			//};

			string serialisedMessage = message; // JsonConvert.SerializeObject(msg);

			var byteMessage = Encoding.UTF8.GetBytes(serialisedMessage);
			var segmnet = new ArraySegment<byte>(byteMessage);
			Console.WriteLine($"Websocket state {client.State}");
			await client.SendAsync(segmnet, WebSocketMessageType.Text, true, cts.Token);
			Console.WriteLine($"Message sent");
		}

		//bool CanSendMessage(string message)
		//{
		//	return IsConnected && !string.IsNullOrEmpty(message);
		//}
		//public bool IsConnected => client.State == WebSocketState.Open;
	}
}
