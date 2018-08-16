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
			WebSocketService wss = new WebSocketService();
			BindingContext = vm = new ChatPageViewModel(username);
		}
	}
}