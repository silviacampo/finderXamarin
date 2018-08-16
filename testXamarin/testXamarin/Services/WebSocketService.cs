using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xamarin.Essentials;

namespace testXamarin.Services
{
	public class WebSocketService
	{
		static ClientWebSocket client = new ClientWebSocket();
		static CancellationTokenSource cts;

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

		static async void ConnectToServerAsync()
		{

#if __IOS__
            await client.ConnectAsync(new Uri("wss://albums.silviacampo.com/wsphotoalbum/wsAlbums?u=system&p=123456"), cts.Token);
#else
			Task connection = client.ConnectAsync(new Uri("wss://albums.silviacampo.com/wsphotoalbum/wsAlbums?u=system&p=123456"), cts.Token);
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
						//var messageBytes = message.Skip(message.Offset).Take(result.Count).ToArray();
						//string serialisedMessae = Encoding.UTF8.GetString(messageBytes);

						try
						{
							//var msg = JsonConvert.DeserializeObject<Message>(serialisedMessae);
							//Messages.Add(msg);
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
				//Console.WriteLine($"Websocket state {client.State}");
			}
		}
	}
}
