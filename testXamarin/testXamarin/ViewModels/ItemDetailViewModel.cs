using System;

using testXamarin.Models;
using testXamarin.Services;
using Xamarin.Forms;

namespace testXamarin.ViewModels
{
    public class ItemDetailViewModel : BaseViewModel
    {
        public Collar Item { get; set; }
		public ISharedLoginDataStore loginDataStore;

        public ItemDetailViewModel(Collar item, ISharedLoginDataStore _loginDataStore)
        {
            Title = item.Name;
			loginDataStore = _loginDataStore;
            Item = item;
        }

		internal string GetMapUrl()
		{
			var username = loginDataStore.GetCredentials().Username;
			var password = loginDataStore.GetCredentials().Password;
			var id = Item.CollarNumber;
			return GlobalService.mapURL + $"?username={username}&password={password}&collarnumber={id}";
		}
	}
}
