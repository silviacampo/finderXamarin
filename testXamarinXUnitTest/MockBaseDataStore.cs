using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using testXamarin.Models;
using testXamarin.Services;

//[assembly: Xamarin.Forms.Dependency(typeof(testXamarin.Services.MockBaseDataStore))]
namespace testXamarinXUnitTest
{
    public class MockBaseDataStore : IDataStore<Base>
    {
        List<Base> items;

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

        public async Task<IEnumerable<Base>> GetItemsAsync(bool forceRefresh = false)
        {
            return await Task.FromResult(items);
        }
	}
}