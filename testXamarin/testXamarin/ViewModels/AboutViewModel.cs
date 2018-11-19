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

            OpenWebCommand = new Command(() => Device.OpenUri(new Uri(Services.GlobalService.aboutusURL)));
        }

        public ICommand OpenWebCommand { get; }
    }
}