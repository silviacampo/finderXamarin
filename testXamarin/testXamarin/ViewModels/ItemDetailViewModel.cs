using System;

using testXamarin.Models;

namespace testXamarin.ViewModels
{
    public class ItemDetailViewModel : BaseViewModel
    {
        public Collar Item { get; set; }
        public ItemDetailViewModel(Collar item = null)
        {
            Title = item?.Name;
            Item = item;
        }
    }
}
