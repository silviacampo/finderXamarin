using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using testXamarin.Models;
using testXamarin.Services;

//[assembly: Xamarin.Forms.Dependency(typeof(testXamarin.Services.MockCollarDataStore))]
namespace testXamarinXUnitTest
{
	public class MockCollarDataStore : IDataStore<Collar>
	{
		List<Collar> collars;

		public MockCollarDataStore(List<Collar> mockCollars)
		{
			collars = new List<Collar>();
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
			var _item = collars.Where((Collar arg) => arg.CollarNumber == item.CollarNumber).FirstOrDefault();
			collars.Remove(_item);
			collars.Add(item);

			return await Task.FromResult(true);
		}

		public async Task<bool> DeleteItemAsync(Collar item)
		{
			var _item = collars.Where((Collar arg) => arg.CollarNumber == item.CollarNumber).FirstOrDefault();
			collars.Remove(_item);

			return await Task.FromResult(true);
		}

		public async Task<Collar> GetItemAsync(byte id)
		{
			return await Task.FromResult(collars.FirstOrDefault(s => s.CollarNumber == id));
		}

		public IEnumerable<Collar> GetItemsAsync(bool forceRefresh = false)
		{
			return collars;
		}

		public void StoreItems(string Text)
		{
			throw new NotImplementedException();
		}

		public void InsertItem(string text)
		{
			throw new NotImplementedException();
		}

		public void UpdateItemCore(string text)
		{
			throw new NotImplementedException();
		}

		public void UpdateItemStatus(string text)
		{
			throw new NotImplementedException();
		}

		public void RemoveItem(int number)
		{
			throw new NotImplementedException();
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
