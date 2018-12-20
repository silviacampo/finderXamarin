using System.Collections.Generic;
using System.ServiceProcess;
using testXamarin.Services;
using Xamarin.Forms;

namespace WPFWindowsService
{
    static class Program
	{
		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		static void Main()
		{
            Forms.Init(new List<System.Reflection.Assembly>() { System.Reflection.Assembly.GetExecutingAssembly() });
            BackGroundSync.Start();
            ServiceBase[] ServicesToRun;
			ServicesToRun = new ServiceBase[]
			{
				new BackgroundService()
			};
			ServiceBase.Run(ServicesToRun);
		}
	}
}
