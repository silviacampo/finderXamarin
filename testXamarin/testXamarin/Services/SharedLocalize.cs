using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;

namespace testXamarin.Services
{
	class SharedLocalize : ILocalize
	{
		private static ILogger logger;

		public SharedLocalize(ILogManager logManager)
		{
			logger = logManager.GetLog();
		}

		public CultureInfo GetCurrentCultureInfo()
		{
			CultureInfo ci = null;
			try
			{
				ci = Thread.CurrentThread.CurrentCulture;
			}
			catch (CultureNotFoundException e)
			{				
				ci = new CultureInfo(GlobalService.DefaultCulture);
				logger.Error("SharedLocalize -  GetCurrentCultureInfo: " + e.Message);
			}
			return ci;
		}

		public void SetLocale(CultureInfo ci)
		{
			Thread.CurrentThread.CurrentCulture = ci;
			Thread.CurrentThread.CurrentUICulture = ci;
		}
	}
}
