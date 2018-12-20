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
			//Forms.Init();
			//BackGroundSync.Start();

			Class1 c = new Class1();

            ServiceBase[] ServicesToRun;
			ServicesToRun = new ServiceBase[]
			{
				new BackgroundService()
			};
			ServiceBase.Run(ServicesToRun);
		}
	}
}
