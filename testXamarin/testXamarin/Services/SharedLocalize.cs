using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;

namespace testXamarin.Services
{
	class SharedLocalize : ILocalize
	{
		public CultureInfo GetCurrentCultureInfo()
		{
			CultureInfo ci = null;
			try
			{
				ci = Thread.CurrentThread.CurrentCulture;
			}
			catch (CultureNotFoundException e1)
			{
				ci = new CultureInfo(GlobalService.DefaultCulture);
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
