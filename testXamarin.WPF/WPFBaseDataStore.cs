using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using testXamarin.Models;
using testXamarin.Services;
using testXamarin.WPF;
using Xamarin.Essentials;
using Xamarin.Forms;

[assembly: Dependency(typeof(WPFBaseDataStore))]
namespace testXamarin.WPF
{
	public class WPFBaseDataStore : DataStore, IDataStore<Base>
	{
		public WPFBaseDataStore()
		{
		}

		public IEnumerable<Base> GetItemsAsync(bool forceRefresh = false)
		{
			var strBases = ReadAppSettings(PreferencesService.Items.bases.ToString()) ?? String.Empty;
			List<Base> bases = new List<Base>();
			if (!string.IsNullOrEmpty(strBases))
			{
				bases = JsonConvert.DeserializeObject<List<Base>>(strBases);
			}
			return bases;
		}

		public void StoreItems(string Text)
		{
			StoreAppSettings(PreferencesService.Items.bases.ToString(), Text);
		}

		public void InsertItem(string Text)
		{			
			try
			{
				List<Base> bases = JsonConvert.DeserializeObject<List<Base>>(ReadAppSettings(PreferencesService.Items.bases.ToString()) ?? string.Empty);
				Base b = JsonConvert.DeserializeObject<Base>(Text);
				bases.Add(b);

				StoreAppSettings(PreferencesService.Items.bases.ToString(), JsonConvert.SerializeObject(bases));
			}
			catch (Exception e) { }
			
		}

		public void UpdateItemStatus(string text)
		{
			try
			{
				List<Base> bases = JsonConvert.DeserializeObject<List<Base>>(ReadAppSettings(PreferencesService.Items.bases.ToString()) ?? string.Empty);
				BaseStatus b = JsonConvert.DeserializeObject<BaseStatus>(text);
				Base found = bases.FirstOrDefault(c => c.BaseNumber == b.BaseNumber);
				found.IsConnected = b.IsConnected;
				found.ConnectedTo = b.ConnectedTo;
				found.IsCharging = b.IsCharging;
				found.IsPlugged = b.IsPlugged;
				found.HasBattery = b.HasBattery;
				found.Battery = b.Battery;
				found.Radio = b.Radio;

				StoreAppSettings(PreferencesService.Items.bases.ToString(), JsonConvert.SerializeObject(bases));
			}
			catch (Exception e) { }
		}

		public void UpdateItemCore(string text)
		{
            try
            {
                List<Base> bases = JsonConvert.DeserializeObject<List<Base>>(ReadAppSettings(PreferencesService.Items.bases.ToString()) ?? string.Empty);
                BaseCore b = JsonConvert.DeserializeObject<BaseCore>(text);
                if (bases != null)
                {
                    Base found = bases.FirstOrDefault(c => c.BaseNumber == b.BaseNumber);
                    if (found != null)
                    {
                        found.Name = b.Name;
                    }
                }
                else {
					bases = new List<Base>
					{
						new Base() { BaseNumber = b.BaseNumber, Name = b.Name }
					};
				}
				StoreAppSettings(PreferencesService.Items.bases.ToString(), JsonConvert.SerializeObject(bases));
			}
			catch (Exception e) { }
		}

		public void RemoveItem(int number)
		{
			try
			{
				List<Base> bases = JsonConvert.DeserializeObject<List<Base>>(ReadAppSettings(PreferencesService.Items.bases.ToString()) ?? string.Empty);
				if (bases != null)
				{
					Base found = bases.FirstOrDefault(c => c.BaseNumber == number);
					if (found != null)
					{
						bases.Remove(found);
					}
				}
				StoreAppSettings(PreferencesService.Items.bases.ToString(), JsonConvert.SerializeObject(bases));
			}
			catch (Exception e) { }
		}

		public void RemoveItems()
		{
			StoreAppSettings(PreferencesService.Items.bases.ToString(), string.Empty);
		}

		public void UpdateItemConfig(int number, ConfigModeTypes type)
		{
			try
			{
				List<Base> bases = JsonConvert.DeserializeObject<List<Base>>(ReadAppSettings(PreferencesService.Items.bases.ToString()) ?? string.Empty);
				if (bases != null)
				{
					Base found = bases.FirstOrDefault(c => c.BaseNumber == number);
					if (found != null)
					{

						StoreAppSettings(PreferencesService.Items.bases.ToString(), JsonConvert.SerializeObject(bases));
					}
				}
			}
			catch (Exception e) { }
		}
	}
}
