using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xamarin.Forms;
using Newtonsoft.Json;
using testXamarin.Models;

namespace testXamarin.ViewModels
{
	public sealed class ChatPageViewModel : INotifyPropertyChanged
	{

		public ChatPageViewModel(string username)
		{
			client = new ClientWebSocket();
			cts = new CancellationTokenSource();
			messages = new ObservableCollection<WebSocketMessage>();

			this.username = username;
			//this.messageText = "{ \"from\": 0, \"to\": 10}";  
			ConnectToServerAsync();
		}

		public bool IsConnected => client.State == WebSocketState.Open;

		public Command SendMessage => sendMessageCommand ??
			(sendMessageCommand = new Command<string>(SendMessageAsync, CanSendMessage));

		ObservableCollection<WebSocketMessage> Messages => messages;

		public string MessageText
		{
			get
			{
				return messageText;
			}
			set
			{
				messageText = value;
				OnPropertyChanged();

				sendMessageCommand.ChangeCanExecute();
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
							Messages.Add(msg);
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
				OnPropertyChanged(nameof(IsConnected));
				sendMessageCommand.ChangeCanExecute();
				Console.WriteLine($"Websocket state {client.State}");
			}
		}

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

		public event PropertyChangedEventHandler PropertyChanged;

		void OnPropertyChanged([CallerMemberName] string propertyName = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}

		readonly ClientWebSocket client;
		readonly CancellationTokenSource cts;
		readonly string username;


		Command<string> sendMessageCommand;
		ObservableCollection<WebSocketMessage> messages;
		string messageText;
	}
}