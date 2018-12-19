using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using testXamarin.Services;

namespace WPFWindowsService
{
	public partial class BackgroundService : ServiceBase
	{
		public BackgroundService()
		{
			InitializeComponent();

			InitializeComponent();
			ServiceName = "FinderService";
			CanStop = true;
			CanPauseAndContinue = true;
			AutoLog = true;
		}

		protected override void OnStart(string[] args)
		{
			BackGroundSync.Start();
		}

		protected override void OnStop()
		{
			BackGroundSync.Stop();
		}
	}
}
