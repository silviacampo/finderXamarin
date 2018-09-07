using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using testXamarin.Services;
using testXamarin.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace testXamarin.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class ChatPage : ContentPage
	{
		ChatPageViewModel vm;

		public ChatPage(string username)
		{
			InitializeComponent();
			//WebSocketService wss = new WebSocketService();
			//WebSocketService.OpenConnection("a","b");
			System.Threading.Thread.Sleep(60000);
			//var messageGet = "{ \"from\": 0, \"to\": 10}";
			//WebSocketService.SendMessageAsync(messageGet); // or whatever param it expects

			BindingContext = vm = new ChatPageViewModel(username);
		}
	}
}