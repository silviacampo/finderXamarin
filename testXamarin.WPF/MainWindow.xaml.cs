using System.IO;
using Xamarin.Forms;
using Xamarin.Forms.Platform.WPF;

namespace testXamarin.WPF
{
    public partial class MainWindow : FormsApplicationPage
    {
		public MainWindow()
        {
            InitializeComponent();
            Forms.Init();
            LoadApplication(new testXamarin.App());

			BackgroundService bs = new BackgroundService();

			if (!ServiceInstaller.ServiceIsInstalled(bs.ServiceName)) {
				//ServiceInstaller.InstallAndStart(bs.ServiceName, bs.ServiceName, Path.Combine(System.Reflection.Assembly.GetExecutingAssembly().Location, "BackgroundService.exe"));
			}
			else {
				//ServiceInstaller.StartService(bs.ServiceName);
			}

			
		}
    }
}
