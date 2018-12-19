using System.ServiceProcess;
using testXamarin.Services;

namespace testXamarin.WPF
{
	public partial class BackgroundService : ServiceBase
	{
		public BackgroundService()
		{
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
