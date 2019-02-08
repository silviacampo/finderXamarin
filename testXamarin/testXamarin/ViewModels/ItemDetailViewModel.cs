using System;

using testXamarin.Models;
using testXamarin.Services;
using Xamarin.Forms;

namespace testXamarin.ViewModels
{
    public class ItemDetailViewModel : BaseViewModel
    {
        public Collar Item { get; set; }
		public ILoginDataStore loginDataStore;
		private User user;

        public ItemDetailViewModel(Collar item, ILoginDataStore _loginDataStore)
        {
            Title = item.Name;
			loginDataStore = _loginDataStore;
            Item = item;
			user = loginDataStore.GetCredentials();
		}

		public string GetMapUrl()
		{
            var username = user.Username;
			var password = user.Password;
			var id = Item.CollarNumber;
			return GlobalService.mapURL + $"?username={username}&password={password}&collarnumber={id}";
		}

		public string GetPassword()
		{
			return user.Password;
		}
	}
}
