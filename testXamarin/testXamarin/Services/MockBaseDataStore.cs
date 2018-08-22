using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using testXamarin.Models;

[assembly: Xamarin.Forms.Dependency(typeof(testXamarin.Services.MockBaseDataStore))]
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
				new Base { BaseId = Guid.NewGuid().ToString(), Name="Bluegiga CR Demo", IsConnected= true, IsPlugged = true, IsCharging = true, Battery=80, HasBattery = true, Radio=50, Text = "First item", Description="This is an item description." },
				new Base { BaseId = Guid.NewGuid().ToString(), Name="[TV] Samsung 7 Series (55) 2", IsConnected= false, IsPlugged = false, IsCharging = false, Battery=0, HasBattery = true, Radio=80, Text = "Second item", Description="This is an item description." },
				new Base { BaseId = Guid.NewGuid().ToString(), Name="test1", IsConnected= true, IsPlugged = true, IsCharging = false, Battery=0, HasBattery = false, Radio=50, Text = "First item", Description="This is an item description." },
				new Base { BaseId = Guid.NewGuid().ToString(), Name="test2", IsConnected= true, IsPlugged = false, IsCharging = false, Battery=80, HasBattery = true, Radio=50, Text = "First item", Description="This is an item description." },
				new Base { BaseId = Guid.NewGuid().ToString(), Name="test3", IsConnected= false, IsPlugged = true, IsCharging = true, Battery=80, HasBattery = true, Radio=50, Text = "First item", Description="This is an item description." },
				//new Item { Id = Guid.NewGuid().ToString(), Name="Other", IsConnected = false, Text = "Third item", Description="This is an item description." },
                //new Item { Id = Guid.NewGuid().ToString(), Text = "Fourth item", Description="This is an item description." },
                //new Item { Id = Guid.NewGuid().ToString(), Text = "Fifth item", Description="This is an item description." },
                //new Item { Id = Guid.NewGuid().ToString(), Text = "Sixth item", Description="This is an item description." },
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
            var _item = items.Where((Base arg) => arg.BaseId == item.BaseId).FirstOrDefault();
            items.Remove(_item);
            items.Add(item);

            return await Task.FromResult(true);
        }

        public async Task<bool> DeleteItemAsync(Base item)
        {
            var _item = items.Where((Base arg) => arg.BaseId == item.BaseId).FirstOrDefault();
            items.Remove(_item);

            return await Task.FromResult(true);
        }

        public async Task<Base> GetItemAsync(string id)
        {
            return await Task.FromResult(items.FirstOrDefault(s => s.BaseId == id));
        }

        public async Task<IEnumerable<Base>> GetItemsAsync(bool forceRefresh = false)
        {
            return await Task.FromResult(items);
        }
	}
}