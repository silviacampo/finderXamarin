using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using testXamarin.Models;

namespace testXamarin.Services
{
    public interface IDataStore<T>
    {
        IEnumerable<T> GetItemsAsync(bool forceRefresh = false);
		void StoreItems(string Text);
		void InsertItem(string text);
		void UpdateItemCore(string text);
		void UpdateItemStatus(string text);
		void RemoveItem(int number);
		void RemoveItems();
		void UpdateItemConfig(int number, ConfigModeTypes type);
	}
}
