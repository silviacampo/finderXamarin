using System.Globalization;
using System.Threading;
using testXamarin.WPF;
using testXamarin.Models;
using Xamarin.Forms;

[assembly: Dependency(typeof(Localize))]
namespace testXamarin.WPF
{
	public class Localize : Services.ILocalize
	{
		public void SetLocale(CultureInfo ci)
		{
			Thread.CurrentThread.CurrentCulture = ci;
			Thread.CurrentThread.CurrentUICulture = ci;
		}
		public CultureInfo GetCurrentCultureInfo()
		{
			CultureInfo ci = null;
			try
			{
				ci = Thread.CurrentThread.CurrentCulture;
			}
			catch (CultureNotFoundException e1)
			{
				ci = new CultureInfo("en");
			}
			return ci;
		}
	}
}