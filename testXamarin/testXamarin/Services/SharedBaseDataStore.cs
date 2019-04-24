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
	public class SharedBaseDataStore : IDataStore<Base>
	{
		protected static ILogger logger;

		public SharedBaseDataStore(ILogManager logManager)
		{
			logger = logManager.GetLog();
		}

		public IEnumerable<Base> GetItemsAsync(bool forceRefresh = false)
		{
			var strBases = Preferences.Get(PreferencesService.Items.bases.ToString(), String.Empty);
			List<Base> bases = new List<Base>();
			if (!string.IsNullOrEmpty(strBases))
			{
				bases = JsonConvert.DeserializeObject<List<Base>>(strBases);
			}
			return bases;
		}

		public void StoreItems(string Text)
		{
			Preferences.Remove(PreferencesService.Items.bases.ToString());
			Preferences.Set(PreferencesService.Items.bases.ToString(), Text);
		}

		public void InsertItem(string Text)
		{			
			try
			{
				List<Base> bases = JsonConvert.DeserializeObject<List<Base>>(Preferences.Get(PreferencesService.Items.bases.ToString(), string.Empty));
				Base b = JsonConvert.DeserializeObject<Base>(Text);
				bases.Add(b);

				Preferences.Remove(PreferencesService.Items.bases.ToString());
				Preferences.Set(PreferencesService.Items.bases.ToString(), JsonConvert.SerializeObject(bases));
			}
			catch (Exception e) {
				logger.Error("SharedBaseDataStore - InsertItem: " + e.Message);
			}
			
		}

		public void UpdateItemStatus(string text)
		{
			try
			{
				List<Base> bases = JsonConvert.DeserializeObject<List<Base>>(Preferences.Get(PreferencesService.Items.bases.ToString(), string.Empty));
				BaseStatus b = JsonConvert.DeserializeObject<BaseStatus>(text);
				Base found = bases.FirstOrDefault(c => c.BaseNumber == b.BaseNumber);
				found.IsConnected = b.IsConnected;
				found.ConnectedTo = b.ConnectedTo;
				found.IsCharging = b.IsCharging;
				found.IsPlugged = b.IsPlugged;
				found.HasBattery = b.HasBattery;
				found.Battery = b.Battery;
				found.Radio = b.Radio;

				Preferences.Remove(PreferencesService.Items.bases.ToString());
				Preferences.Set(PreferencesService.Items.bases.ToString(), JsonConvert.SerializeObject(bases));
			}
			catch (Exception e) {
				logger.Error("SharedBaseDataStore - UpdateItemStatus: " + e.Message);
			}
		}

		public void UpdateItemCore(string text)
		{
            try
            {
                List<Base> bases = JsonConvert.DeserializeObject<List<Base>>(Preferences.Get(PreferencesService.Items.bases.ToString(), string.Empty));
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
				Preferences.Remove(PreferencesService.Items.bases.ToString());
				Preferences.Set(PreferencesService.Items.bases.ToString(), JsonConvert.SerializeObject(bases));
			}
			catch (Exception e) {
				logger.Error("SharedBaseDataStore - UpdateItemCore: " + e.Message);
			}
		}

		public void RemoveItem(int number)
		{
			try
			{
				List<Base> bases = JsonConvert.DeserializeObject<List<Base>>(Preferences.Get(PreferencesService.Items.bases.ToString(), string.Empty));
				if (bases != null)
				{
					Base found = bases.FirstOrDefault(c => c.BaseNumber == number);
					if (found != null)
					{
						bases.Remove(found);
					}
				}
				Preferences.Remove(PreferencesService.Items.bases.ToString());
				Preferences.Set(PreferencesService.Items.bases.ToString(), JsonConvert.SerializeObject(bases));
			}
			catch (Exception e) {
				logger.Error("SharedBaseDataStore - RemoveItem: " + e.Message);
			}
		}

		public void RemoveItems()
		{
			Preferences.Remove(PreferencesService.Items.bases.ToString());
		}

		public void UpdateItemConfig(int number, ConfigModeTypes type)
		{
			try
			{
				List<Base> bases = JsonConvert.DeserializeObject<List<Base>>(Preferences.Get(PreferencesService.Items.bases.ToString(), string.Empty));
				if (bases != null)
				{
					Base found = bases.FirstOrDefault(c => c.BaseNumber == number);
					if (found != null)
					{

						Preferences.Remove(PreferencesService.Items.bases.ToString());
						Preferences.Set(PreferencesService.Items.bases.ToString(), JsonConvert.SerializeObject(bases));
					}
				}
			}
			catch (Exception e) {
				logger.Error("SharedBaseDataStore - UpdateItemConfig: " + e.Message);
			}
		}
	}
}
