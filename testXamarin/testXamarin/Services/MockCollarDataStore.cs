using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using testXamarin.Models;

//[assembly: Xamarin.Forms.Dependency(typeof(testXamarin.Services.MockCollarDataStore))]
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
				new Collar { CollarNumber = 1, Name="Peppa", IsConnected= true, IsGPSConnected= false, Battery=100, Radio=90 },
				new Collar { CollarNumber = 2, Name="Hunter", IsConnected= false, IsGPSConnected = true,  Battery=50, Radio=20 },
				new Collar { CollarNumber = 3, Name="Peppa2", IsConnected= true, IsGPSConnected= true, Battery=80, Radio=9 },
				new Collar { CollarNumber = 4, Name="Peppa3", IsConnected= false, IsGPSConnected= false, Battery=20, Radio=90 },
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

		public async Task<IEnumerable<Collar>> GetItemsAsync(bool forceRefresh = false)
		{
			return await Task.FromResult(collars);
		}
	}
}
