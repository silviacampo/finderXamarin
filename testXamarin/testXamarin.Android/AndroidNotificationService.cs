using Android.Widget;
using testXamarin.Droid;
using testXamarin.Services;
using Xamarin.Forms;

[assembly: Dependency(typeof(AndroidNotificationService))]
namespace testXamarin.Droid
{
	class AndroidNotificationService : INotificationService
	{
		public void ShowLongToast(string message)
		{
			Toast.MakeText(Android.App.Application.Context, message, ToastLength.Long).Show();
		}

		public void ShowToast(string message)
		{
			Toast.MakeText(Android.App.Application.Context, message, ToastLength.Short).Show();
		}
	}
}