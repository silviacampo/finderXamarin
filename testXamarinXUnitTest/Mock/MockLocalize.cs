using System.Globalization;
using System.Threading;
using testXamarin.Services;

namespace testXamarinXUnitTest
{
	internal class MockLocalize : ILocalize
	{
		public CultureInfo GetCurrentCultureInfo()
		{
			return new CultureInfo("en");
		}

		public void SetLocale(CultureInfo ci)
		{
			Thread.CurrentThread.CurrentCulture = ci;
			Thread.CurrentThread.CurrentUICulture = ci;
		}
	}
}