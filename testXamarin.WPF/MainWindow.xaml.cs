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

			string serviceName = "FinderService";

			if (!ServiceInstaller.ServiceIsInstalled(serviceName)) {
				
				ServiceInstaller.InstallAndStart(serviceName, serviceName, Path.Combine(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location), "WPFWindowsService.exe"));
			}
			else {
				ServiceInstaller.StartService(serviceName);
			}

			
		}
    }
}
