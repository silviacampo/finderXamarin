using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using testXamarin.Models;
using testXamarin.Services;
using testXamarin.WPF;

[assembly: Xamarin.Forms.Dependency(typeof(WPFCollarDataStore))]
namespace testXamarin.WPF
{
	public class WPFCollarDataStore : DataStore, IDataStore<Collar>
	{
		public WPFCollarDataStore()
		{
		}

		public IEnumerable<Collar> GetItemsAsync(bool forceRefresh = false)
		{
			var strCollars = ReadAppSettings(PreferencesService.Items.collars.ToString()) ?? String.Empty;
			List<Collar> collars = new List<Collar>();
			if (!string.IsNullOrEmpty(strCollars))
			{
				collars = JsonConvert.DeserializeObject<List<Collar>>(strCollars);
			}
			return collars;
		}

		public void StoreItems(string Text)
		{
			StoreAppSettings(PreferencesService.Items.collars.ToString(), Text);
		}

		public void InsertItem(string text)
		{
			try
			{
				List<Collar> collars = JsonConvert.DeserializeObject<List<Collar>>(ReadAppSettings(PreferencesService.Items.collars.ToString()) ?? string.Empty);
				Collar b = JsonConvert.DeserializeObject<Collar>(text);
				Collar found = collars.FirstOrDefault(c => c.CollarNumber == b.CollarNumber);
				if (found != default(Collar))
				{
					collars.Remove(found);
				}
				collars.Add(b);

				StoreAppSettings(PreferencesService.Items.collars.ToString(), JsonConvert.SerializeObject(collars));
			}
			catch (Exception e) { }
		}

		public void UpdateItemCore(string text)
		{
			try
			{
				List<Collar> collars = JsonConvert.DeserializeObject<List<Collar>>(ReadAppSettings(PreferencesService.Items.collars.ToString()) ?? string.Empty);
				CollarCore b = JsonConvert.DeserializeObject<CollarCore>(text);
				if (collars != null)
                {
                    Collar found = collars.FirstOrDefault(c => c.CollarNumber == b.CollarNumber);
                    if (found != null)
                    {
                        found.Name = b.Name;
						found.IsLost = b.IsLost;
					}
                }
                else
                {
					collars = new List<Collar>
					{
						new Collar() { BaseNumber = b.CollarNumber, Name = b.Name }
					};
				}
                StoreAppSettings(PreferencesService.Items.collars.ToString(), JsonConvert.SerializeObject(collars));
			}
			catch (Exception e) {
                Console.WriteLine($"Saving preferences: {e.Message}");
            }
		}

		public void UpdateItemStatus(string text)
		{
			try
			{
				List<Collar> collars = JsonConvert.DeserializeObject<List<Collar>>(ReadAppSettings(PreferencesService.Items.collars.ToString()) ?? string.Empty);
				CollarStatus b = JsonConvert.DeserializeObject<CollarStatus>(text);
				Collar found = collars.FirstOrDefault(c => c.CollarNumber == b.CollarNumber);
				found.BaseNumber = b.BaseNumber;
				found.IsConnected = b.IsConnected;
				found.ConnectedTo = b.ConnectedTo;
				found.IsGPSConnected = b.IsGPSConnected;
				found.Battery = b.Battery;
				found.Radio = b.Radio;

				StoreAppSettings(PreferencesService.Items.collars.ToString(), JsonConvert.SerializeObject(collars));
			}
			catch (Exception e) { }
		}

		public void RemoveItem(int number)
		{
			try
			{
				List<Collar> collars = JsonConvert.DeserializeObject<List<Collar>>(ReadAppSettings(PreferencesService.Items.collars.ToString()) ?? string.Empty);
				if (collars != null)
				{
					Collar found = collars.FirstOrDefault(c => c.CollarNumber == number);
					if (found != null) {
						collars.Remove(found);
					}
				}
				StoreAppSettings(PreferencesService.Items.collars.ToString(), JsonConvert.SerializeObject(collars));
			}
			catch (Exception e) { }
		}

		public void RemoveItems()
		{
			StoreAppSettings(PreferencesService.Items.collars.ToString(), string.Empty);
		}
		public void UpdateItemConfig(int number, ConfigModeTypes type)
		{
			try
			{
				List<Collar> collars = JsonConvert.DeserializeObject<List<Collar>>(ReadAppSettings(PreferencesService.Items.collars.ToString()) ?? string.Empty);
				if (collars != null)
				{
					Collar found = collars.FirstOrDefault(c => c.CollarNumber == number);
					if (found != null)
					{
						found.IsLost = (type == ConfigModeTypes.Emergency);

						StoreAppSettings(PreferencesService.Items.collars.ToString(), JsonConvert.SerializeObject(collars));
					}
				}
			}
			catch (Exception e)
			{
				Console.WriteLine($"Saving preferences: {e.Message}");
			}
		}
	}
}
