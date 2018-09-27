using System;

using testXamarin.Models;

namespace testXamarin.ViewModels
{
    public class ItemDetailOfflineViewModel : BaseViewModel
    {
        public Collar Item { get; set; }
        public ItemDetailOfflineViewModel(Collar item = null)
        {
            Title = item?.Name;
            Item = item;
        }
    }
}
