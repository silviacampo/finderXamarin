using System;
using System.Threading.Tasks;
using testXamarin.Services;
using testXamarin.ViewModels;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace testXamarin.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class LoginPage : ContentPage
	{
		private static ILogger logger = DependencyService.Get<ILogManager>().GetLog();

		public LoginPage ()
		{
			var vm = new LoginViewModel();
			this.BindingContext = vm;
			vm.DisplayInvalidLoginPrompt += () => DisplayAlert("Error", "Invalid Login, try again", "OK");

			InitializeComponent();

			Username.Completed += (object sender, EventArgs e) =>
			{
				Password.Focus();
			};

			Password.Completed += (object sender, EventArgs e) =>
			{
				vm.SubmitCommand.Execute(null);
			};

			logger.Debug("Debug Clicked");
			//TODO	
			Task.Run(() => GPSService.getLocationAsync());
		}
	}
}