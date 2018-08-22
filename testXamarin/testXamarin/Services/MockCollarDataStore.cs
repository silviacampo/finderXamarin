using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using testXamarin.Models;

[assembly: Xamarin.Forms.Dependency(typeof(testXamarin.Services.MockCollarDataStore))]
namespace testXamarin.Services
{
		public class MockCollarDataStore : IDataStore<Collar>
		{
			List<Collar> collars;

			public MockCollarDataStore()
			{
				collars = new List<Collar>();
				var mockCollars = new List<Collar>
			{
				new Collar { CollarId = Guid.NewGuid().ToString(), Name="Peppa", IsConnected= true, IsGPSConnected= false, Battery=100, Radio=90, Description="This is an item description." },
				new Collar { CollarId = Guid.NewGuid().ToString(), Name="Hunter", IsConnected= false, IsGPSConnected = true,  Battery=50, Radio=20, Description="This is an item description." },
				new Collar { CollarId = Guid.NewGuid().ToString(), Name="Peppa2", IsConnected= true, IsGPSConnected= true, Battery=80, Radio=9, Description="This is an item description." },
				new Collar { CollarId = Guid.NewGuid().ToString(), Name="Peppa3", IsConnected= false, IsGPSConnected= false, Battery=20, Radio=90, Description="This is an item description." },
				//new Item { Id = Guid.NewGuid().ToString(), Name="Other", IsConnected = false, Text = "Third item", Description="This is an item description." },
                //new Item { Id = Guid.NewGuid().ToString(), Text = "Fourth item", Description="This is an item description." },
                //new Item { Id = Guid.NewGuid().ToString(), Text = "Fifth item", Description="This is an item description." },
                //new Item { Id = Guid.NewGuid().ToString(), Text = "Sixth item", Description="This is an item description." },
            };

				foreach (var item in mockCollars)
				{
					collars.Add(item);
				}

			}

			public async Task<bool> AddItemAsync(Collar item)
			{
				collars.Add(item);

				return await Task.FromResult(true);
			}

			public async Task<bool> UpdateItemAsync(Collar item)
			{
				var _item = collars.Where((Collar arg) => arg.CollarId == item.CollarId).FirstOrDefault();
				collars.Remove(_item);
				collars.Add(item);

				return await Task.FromResult(true);
			}

			public async Task<bool> DeleteItemAsync(Collar item)
			{
				var _item = collars.Where((Collar arg) => arg.CollarId == item.CollarId).FirstOrDefault();
				collars.Remove(_item);

				return await Task.FromResult(true);
			}

			public async Task<Collar> GetItemAsync(string id)
			{
				return await Task.FromResult(collars.FirstOrDefault(s => s.CollarId == id));
			}

			public async Task<IEnumerable<Collar>> GetItemsAsync(bool forceRefresh = false)
			{
				return await Task.FromResult(collars);
			}
		}
}
