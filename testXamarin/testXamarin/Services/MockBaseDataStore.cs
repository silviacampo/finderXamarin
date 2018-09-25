using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using testXamarin.Models;

//[assembly: Xamarin.Forms.Dependency(typeof(testXamarin.Services.MockBaseDataStore))]
namespace testXamarin.Services
{
    public class MockBaseDataStore : IDataStore<Base>
    {
        List<Base> items;

        public MockBaseDataStore()
        {
            items = new List<Base>();
			var mockItems = new List<Base>
			{
				new Base { BaseNumber = 1, Name="Bluegiga CR Demo", IsConnected= true, IsPlugged = true, IsCharging = true, Battery=80, HasBattery = true, Radio=50},
				new Base { BaseNumber = 2, Name="[TV] Samsung 7 Series (55) 2", IsConnected= false, IsPlugged = false, IsCharging = false, Battery=0, HasBattery = true, Radio=80},
				new Base { BaseNumber = 3, Name="test1", IsConnected= true, IsPlugged = true, IsCharging = false, Battery=0, HasBattery = false, Radio=50},
				new Base { BaseNumber = 4, Name="test2", IsConnected= true, IsPlugged = false, IsCharging = false, Battery=80, HasBattery = true, Radio=50},
				new Base { BaseNumber = 5, Name="test3", IsConnected= false, IsPlugged = true, IsCharging = true, Battery=80, HasBattery = true, Radio=50},
            };

            foreach (var item in mockItems)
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