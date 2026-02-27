using System.IO;
using Xamarin.Forms;
using Xamarin.Forms.Platform.WPF;

namespace testXamarin.WPF
{
    public partial class MainWindow : FormsApplicationPage
    {
		public MainWindow()
        {
			//https://docs.microsoft.com/en-us/windows/uwp/app-resources/localize-strings-ui-manifest

			InitializeComponent();
            Forms.Init();
            LoadApplication(new testXamarin.App());

			string serviceName = "TrenTrenService";

			if (!ServiceInstaller.ServiceIsInstalled(serviceName)) {

				//string path = Path.Combine(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location), "WPFWindowsService.exe");
				//ServiceInstaller.InstallAndStart(serviceName, serviceName, path);
			}
			else {
				//ServiceInstaller.StartService(serviceName);
			}

			
		}
    }
}
