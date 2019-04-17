using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using testXamarin.Models;
using testXamarin.Services;

//[assembly: Xamarin.Forms.Dependency(typeof(testXamarin.Services.MockBaseDataStore))]
namespace testXamarinXUnitTest
{
    public class MockBaseDataStore : IDataStore<Base>
    {
        public List<Base> items;

		public MockBaseDataStore(List<Base> MockItems)
        {
            items = new List<Base>();
            foreach (var item in MockItems)
            {
                items.Add(item);
            }

		}

		public async Task<bool> AddItemAsync(Base item)
        {
            items.Add(item);

            return await Task.FromResult(true);
        }

        public async Task<bool> UpdateItemAsync(Base item)
        {
            var _item = items.Where((Base arg) => arg.BaseNumber == item.BaseNumber).FirstOrDefault();
            items.Remove(_item);
            items.Add(item);

            return await Task.FromResult(true);
        }

        public async Task<bool> DeleteItemAsync(Base item)
        {
            var _item = items.Where((Base arg) => arg.BaseNumber == item.BaseNumber).FirstOrDefault();
            items.Remove(_item);

            return await Task.FromResult(true);
        }

        public async Task<Base> GetItemAsync(byte id)
        {
            return await Task.FromResult(items.FirstOrDefault(s => s.BaseNumber == id));
        }

        public IEnumerable<Base> GetItemsAsync(bool forceRefresh = false)
        {
            return items;
        }

		public void StoreItems(string Text)
		{
			items = JsonConvert.DeserializeObject<List<Base>>(Text);
		}

		public void InsertItem(string text)
		{
			items.Add(JsonConvert.DeserializeObject<Base>(text));
		}

		public void UpdateItemCore(string text)
		{
			BaseCore bc = JsonConvert.DeserializeObject<BaseCore>(text);
			items.FirstOrDefault((Base arg) => arg.BaseNumber == bc.BaseNumber).Name = bc.Name; 
		}

		public void UpdateItemStatus(string text)
		{
			BaseStatus bc = JsonConvert.DeserializeObject<BaseStatus>(text);
			items.FirstOrDefault((Base arg) => arg.BaseNumber == bc.BaseNumber).IsConnected = bc.IsConnected;
			items.FirstOrDefault((Base arg) => arg.BaseNumber == bc.BaseNumber).IsPlugged = bc.IsPlugged;
			items.FirstOrDefault((Base arg) => arg.BaseNumber == bc.BaseNumber).Battery = bc.Battery;
		}

		public void RemoveItem(int number)
		{
			items.Remove(items.FirstOrDefault((Base arg) => arg.BaseNumber == number));
		}

		public void RemoveItems()
		{
			throw new NotImplementedException();
		}

		public void UpdateItemConfig(int number, ConfigModeTypes type)
		{
			throw new NotImplementedException();
		}
	}
}