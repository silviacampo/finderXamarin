using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using testXamarin.Models;
using Xamarin.Essentials;

[assembly: Xamarin.Forms.Dependency(typeof(testXamarin.Services.SharedBaseDataStore))]
namespace testXamarin.Services
{
	class SharedBaseDataStore : IDataStore<Base>
	{
		List<Base> items;
		List<Base> bases;

		public SharedBaseDataStore()
		{
			items = new List<Base>();
			var mockItems = new List<Base>
			{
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
			var _item = bases.Where((Base arg) => arg.BaseNumber == item.BaseNumber).FirstOrDefault();
			bases.Remove(_item);
			bases.Add(item);
			StoreBases(JsonConvert.SerializeObject(bases));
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
			return await Task.FromResult(bases.FirstOrDefault(s => s.BaseNumber == id));
		}

		public async Task<IEnumerable<Base>> GetItemsAsync(bool forceRefresh = false)
		{
			var strBases = Preferences.Get(PreferencesService.Items.bases.ToString(), String.Empty);
			bases = JsonConvert.DeserializeObject<List<Base>>(strBases);
			return await Task.FromResult(bases);
		}

		public static void StoreBases(string Text)
		{
			Preferences.Remove(PreferencesService.Items.bases.ToString());
			Preferences.Set(PreferencesService.Items.bases.ToString(), Text);
		}

		public static void UpdateBase(string Text)
		{			
			try
			{
				List<Base> bases = JsonConvert.DeserializeObject<List<Base>>(Preferences.Get(PreferencesService.Items.bases.ToString(), string.Empty));
				Base b = JsonConvert.DeserializeObject<Base>(Text);
				Base found = bases.FirstOrDefault(c => c.BaseNumber == c.BaseNumber);
				if (found != default(Base)) {
					bases.Remove(found);
				}
				bases.Add(b);

				Preferences.Remove(PreferencesService.Items.bases.ToString());
				Preferences.Set(PreferencesService.Items.bases.ToString(), JsonConvert.SerializeObject(bases));
			}
			catch (Exception e) { }
			
		}
	}
}
