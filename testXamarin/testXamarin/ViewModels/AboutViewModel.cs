using System;
using System.Windows.Input;

using Xamarin.Forms;

namespace testXamarin.ViewModels
{
    public class AboutViewModel : BaseViewModel
    {
        public AboutViewModel()
        {
            Title = "About";

            OpenWebCommand = new Command(() => Device.OpenUri(new Uri("https://test.whereisfinder.com/aboutus")));
        }

        public ICommand OpenWebCommand { get; }
    }
}