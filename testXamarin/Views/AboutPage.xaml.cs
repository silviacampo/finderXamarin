using System;
using testXamarin.Services;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace testXamarin.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class AboutPage : ContentPage
	{
		public AboutPage ()
		{
			InitializeComponent ();

			/*var saveButton = new Button { Text = "Save" };
			saveButton.Clicked += (sender, e) => {
				DependencyService.Get<ISaveAndLoad>().SaveText("temp.txt", input.Text);
			};
			var loadButton = new Button { Text = "Load" };
			loadButton.Clicked += (sender, e) => {
				output.Text = DependencyService.Get<ISaveAndLoad>().LoadText("temp.txt");
			};
			*/
		}
	}
}