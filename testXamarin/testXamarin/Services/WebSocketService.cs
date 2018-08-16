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
		readonly ClientWebSocket client;
		readonly CancellationTokenSource cts;
		Command<string> sendMessageCommand;

		public WebSocketService()
		{
			client = new ClientWebSocket();
			cts = new CancellationTokenSource();

			ConnectToServerAsync();
		}


		public static bool ConnectionOpen()
		{

			return false;
		}

		public static bool HasNetworkAccess()
		{

			return Connectivity.NetworkAccess == NetworkAccess.Internet;
		}


		//can open connection if can login
		public static bool OpenConnection(string username, string password)
		{
			//ConnectToServerAsync();
			return true;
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
				OpenConnection(username, password);
			}
		}

		async void ConnectToServerAsync()
		{

#if __IOS__
            await client.ConnectAsync(new Uri("wss://albums.silviacampo.com/wsphotoalbum/wsAlbums?u=system&p=123456"), cts.Token);
#else
			await client.ConnectAsync(new Uri("wss://albums.silviacampo.com/wsphotoalbum/wsAlbums?u=system&p=123456"), cts.Token);
#endif

			UpdateClientState();

			await Task.Factory.StartNew(async () =>
			{
				while (true)
				{
					WebSocketReceiveResult result;
					var message = new ArraySegment<byte>(new byte[4096]);
					do
					{
						result = await client.ReceiveAsync(message, cts.Token);
						var messageBytes = message.Skip(message.Offset).Take(result.Count).ToArray();
						string serialisedMessae = Encoding.UTF8.GetString(messageBytes);

						try
						{
							var msg = JsonConvert.DeserializeObject<WebSocketMessage>(serialisedMessae);
							
							var messageGet = "{ \"from\": 0, \"to\": 10}";
							SendMessage.Execute(messageGet); // or whatever param it expects
						}
						catch (Exception ex)
						{
							Console.WriteLine($"Invalide message format. {ex.Message}");
						}

					} while (!result.EndOfMessage);
				}
			}, cts.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default);

			void UpdateClientState()
			{
				//OnPropertyChanged(nameof(IsConnected));
				//sendMessageCommand.ChangeCanExecute();
				Console.WriteLine($"Websocket state {client.State}");
			}
		}

		public Command SendMessage => sendMessageCommand ??
			(sendMessageCommand = new Command<string>(SendMessageAsync, CanSendMessage));

		async void SendMessageAsync(string message)
		{
			var msg = new WebSocketMessage
			{
				MessagDateTime = DateTime.Now,
				Text = message,
				UserId = "Me"
			};

			string serialisedMessage = JsonConvert.SerializeObject(msg);

			var byteMessage = Encoding.UTF8.GetBytes(serialisedMessage);
			var segmnet = new ArraySegment<byte>(byteMessage);
			Console.WriteLine($"Websocket state {client.State}");
			await client.SendAsync(segmnet, WebSocketMessageType.Text, true, cts.Token);
			Console.WriteLine($"Websocket state {client.State}");
			//MessageText = string.Empty;
		}

		bool CanSendMessage(string message)
		{
			return IsConnected && !string.IsNullOrEmpty(message);
		}
		public bool IsConnected => client.State == WebSocketState.Open;
	}
}
