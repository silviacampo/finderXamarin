using testXamarin.Models;
using testXamarin.Services;
using Xamarin.Forms;

namespace testXamarin.ViewModels
{
	public class ItemDetailViewModel : BaseViewModel
    {
        public Collar Item { get; set; }
		public ILoginDataStore loginDataStore;
		IDeviceInfoDataStore deviceInfoDataStore;
		private User user;

        public ItemDetailViewModel(Collar item, ILoginDataStore _loginDataStore, IDeviceInfoDataStore _deviceInfoDataStore)
        {
            Title = item.Name;
			loginDataStore = _loginDataStore;
			deviceInfoDataStore = _deviceInfoDataStore;
			Item = item;
			user = loginDataStore.GetCredentials();
		}

		public string GetMapUrl()
		{
            var username = user.Username;
			var id = Item.CollarNumber;

			if (!GlobalService.WebviewJSUnsupportedPlatforms.Contains(Device.RuntimePlatform))
			{
				return GlobalService.domainURL + $"/Identity/Account/SilentLogin?Username={username}&Language={user.Language?.Name ?? GlobalService.DefaultCulture}&ReturnUrl=%2FPet%2FMap%3Fusername%3D{username}%26collarnumber%3D{id}";
			}
			else
			{
				string deviceGuid = deviceInfoDataStore.GetId().Replace("\"", "");
				return GlobalService.mapURL + $"?u={username}&g={deviceGuid}&cn={id}&lg={user.Language?.Name ?? GlobalService.DefaultCulture}";
			}
		}

		public string GetPassword()
		{
			return user.Password;
		}
	}
}
