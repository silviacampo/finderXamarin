using System;

using testXamarin.Models;

namespace testXamarin.ViewModels
{
    public class ItemDetailViewModel : BaseViewModel
    {
        public Base Item { get; set; }
        public ItemDetailViewModel(Base item = null)
        {
            Title = item?.Text;
            Item = item;
        }
    }
}
