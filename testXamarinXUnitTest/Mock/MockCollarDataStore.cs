using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using testXamarin.Models;
using testXamarin.Services;

//[assembly: Xamarin.Forms.Dependency(typeof(testXamarin.Services.MockCollarDataStore))]
namespace testXamarinXUnitTest
{
	public class MockCollarDataStore : IDataStore<Collar>
	{
		public List<Collar> collars;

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
			collars = JsonConvert.DeserializeObject<List<Collar>>(Text);
		}

		public void InsertItem(string text)
		{
			collars.Add(JsonConvert.DeserializeObject<Collar>(text));
		}

		public void UpdateItemCore(string text)
		{
			CollarCore bc = JsonConvert.DeserializeObject<CollarCore>(text);
			collars.FirstOrDefault((Collar arg) => arg.CollarNumber == bc.CollarNumber).Name = bc.Name;
		}

		public void UpdateItemStatus(string text)
		{
			CollarStatus bc = JsonConvert.DeserializeObject<CollarStatus>(text);
			collars.FirstOrDefault((Collar arg) => arg.CollarNumber == bc.CollarNumber).IsConnected = bc.IsConnected;
			collars.FirstOrDefault((Collar arg) => arg.CollarNumber == bc.CollarNumber).IsGPSConnected = bc.IsGPSConnected;
			collars.FirstOrDefault((Collar arg) => arg.CollarNumber == bc.CollarNumber).Battery = bc.Battery;
		}

		public void RemoveItem(int number)
		{
			collars.Remove(collars.FirstOrDefault((Collar arg) => arg.CollarNumber == number));
		}

		public void RemoveItems()
		{
			collars = null;
		}

		public void UpdateItemConfig(int number, ConfigModeTypes type)
		{
			Collar found = collars.FirstOrDefault(c => c.CollarNumber == number);
			if (found != null)
			{
				found.IsLost = (type == ConfigModeTypes.Emergency);
			}
		}
	}
}
