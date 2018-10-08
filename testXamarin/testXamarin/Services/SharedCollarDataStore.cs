using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using testXamarin.Models;
using Xamarin.Essentials;

[assembly: Xamarin.Forms.Dependency(typeof(testXamarin.Services.SharedCollarDataStore))]
namespace testXamarin.Services
{
	public class SharedCollarDataStore : IDataStore<Collar>
	{
		List<Collar> collars;

		public SharedCollarDataStore()
		{
			collars = new List<Collar>();
			var mockCollars = new List<Collar>
			{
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
			var strCollars = Preferences.Get(PreferencesService.Items.collars.ToString(), String.Empty);
			collars = new List<Collar>();
			if (!string.IsNullOrEmpty(strCollars))
			{
				collars = JsonConvert.DeserializeObject<List<Collar>>(strCollars);
			}
			return await Task.FromResult(collars);
		}

		public static void StoreCollars(string Text)
		{
			Preferences.Remove(PreferencesService.Items.collars.ToString());
			Preferences.Set(PreferencesService.Items.collars.ToString(), Text);
		}

		internal static void InsertCollar(string text)
		{
			try
			{
				List<Collar> collars = JsonConvert.DeserializeObject<List<Collar>>(Preferences.Get(PreferencesService.Items.collars.ToString(), string.Empty));
				Collar b = JsonConvert.DeserializeObject<Collar>(text);
				Collar found = collars.FirstOrDefault(c => c.CollarNumber == b.CollarNumber);
				if (found != default(Collar))
				{
					collars.Remove(found);
				}
				collars.Add(b);

				Preferences.Remove(PreferencesService.Items.collars.ToString());
				Preferences.Set(PreferencesService.Items.collars.ToString(), JsonConvert.SerializeObject(collars));
			}
			catch (Exception e) { }
		}

		internal static void UpdateCollarCore(string text)
		{
			try
			{
				List<Collar> collars = JsonConvert.DeserializeObject<List<Collar>>(Preferences.Get(PreferencesService.Items.collars.ToString(), string.Empty));
				CollarCore b = JsonConvert.DeserializeObject<CollarCore>(text);
				if (collars != null)
                {
                    Collar found = collars.FirstOrDefault(c => c.CollarNumber == b.CollarNumber);
                    if (found != null)
                    {
                        found.Name = b.Name;
                    }
                }
                else
                {
					collars = new List<Collar>
					{
						new Collar() { BaseNumber = b.CollarNumber, Name = b.Name }
					};
				}
                Preferences.Remove(PreferencesService.Items.collars.ToString());
				Preferences.Set(PreferencesService.Items.collars.ToString(), JsonConvert.SerializeObject(collars));
			}
			catch (Exception e) {
                Console.WriteLine($"Saving preferences: {e.Message}");
            }
		}

		public static void UpdateCollarStatus(string text)
		{
			try
			{
				List<Collar> collars = JsonConvert.DeserializeObject<List<Collar>>(Preferences.Get(PreferencesService.Items.collars.ToString(), string.Empty));
				CollarStatus b = JsonConvert.DeserializeObject<CollarStatus>(text);
				Collar found = collars.FirstOrDefault(c => c.CollarNumber == b.CollarNumber);
				found.IsConnected = b.IsConnected;
				found.IsGPSConnected = b.IsGPSConnected;
				found.Battery = b.Battery;
				found.Radio = b.Radio;

				Preferences.Remove(PreferencesService.Items.collars.ToString());
				Preferences.Set(PreferencesService.Items.collars.ToString(), JsonConvert.SerializeObject(collars));
			}
			catch (Exception e) { }
		}

		public static void RemoveCollar(int number)
		{
			try
			{
				List<Collar> collars = JsonConvert.DeserializeObject<List<Collar>>(Preferences.Get(PreferencesService.Items.collars.ToString(), string.Empty));
				if (collars != null)
				{
					Collar found = collars.FirstOrDefault(c => c.CollarNumber == number);
					if (found != null) {
						collars.Remove(found);
					}
				}
				Preferences.Remove(PreferencesService.Items.collars.ToString());
				Preferences.Set(PreferencesService.Items.collars.ToString(), JsonConvert.SerializeObject(collars));
			}
			catch (Exception e) { }
		}
	}
}
