using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using testXamarin.Models;
using Xamarin.Essentials;
using Xamarin.Forms;

[assembly: Xamarin.Forms.Dependency(typeof(testXamarin.Services.SharedCollarDataStore))]
namespace testXamarin.Services
{
    public class SharedCollarDataStore : IDataStore<Collar>
	{
        protected static ILogger logger;

        public SharedCollarDataStore(ILogManager logManager)
		{
			logger = logManager.GetLog();
		}

		public IEnumerable<Collar> GetItemsAsync(bool forceRefresh = false)
		{
			var strCollars = Preferences.Get(PreferencesService.Items.collars.ToString(), String.Empty);
			List<Collar> collars = new List<Collar>();
			if (!string.IsNullOrEmpty(strCollars))
			{
				collars = JsonConvert.DeserializeObject<List<Collar>>(strCollars);
			}
			return collars;
		}

		public void StoreItems(string Text)
		{
			Preferences.Remove(PreferencesService.Items.collars.ToString());
			Preferences.Set(PreferencesService.Items.collars.ToString(), Text);
		}

		public void InsertItem(string text)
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
			catch (Exception e) {
				logger.Error("SharedCollarDataStore - InsertItem: " + e.Message);
			}
		}

		public void UpdateItemCore(string text)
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
                Preferences.Remove(PreferencesService.Items.collars.ToString());
				Preferences.Set(PreferencesService.Items.collars.ToString(), JsonConvert.SerializeObject(collars));
			}
			catch (Exception e) {
				logger.Error("SharedCollarDataStore - UpdateItem: " + e.Message);
			}
		}

		public void UpdateItemStatus(string text)
		{
			try
			{
				List<Collar> collars = JsonConvert.DeserializeObject<List<Collar>>(Preferences.Get(PreferencesService.Items.collars.ToString(), string.Empty));
				CollarStatus b = JsonConvert.DeserializeObject<CollarStatus>(text);
				Collar found = collars.FirstOrDefault(c => c.CollarNumber == b.CollarNumber);
				found.BaseNumber = b.BaseNumber;
				found.IsConnected = b.IsConnected;
				found.ConnectedTo = b.ConnectedTo;
				found.IsGPSConnected = b.IsGPSConnected;
				found.Battery = b.Battery;
				found.Radio = b.Radio;

				Preferences.Remove(PreferencesService.Items.collars.ToString());
				Preferences.Set(PreferencesService.Items.collars.ToString(), JsonConvert.SerializeObject(collars));
			}
			catch (Exception e) {
				logger.Error("SharedCollarDataStore - UpdateItem: " + e.Message);
			}
		}

		public void RemoveItem(int number)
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
			catch (Exception e) {
				logger.Error("SharedCollarDataStore - RemoveItem: " + e.Message);
			}
		}

		public void RemoveItems()
		{
			Preferences.Remove(PreferencesService.Items.collars.ToString());
		}

		public void UpdateItemConfig(int number, ConfigModeTypes type)
		{
			try
			{
				List<Collar> collars = JsonConvert.DeserializeObject<List<Collar>>(Preferences.Get(PreferencesService.Items.collars.ToString(), string.Empty));
				if (collars != null)
				{
					Collar found = collars.FirstOrDefault(c => c.CollarNumber == number);
					if (found != null)
					{
						found.IsLost = (type == ConfigModeTypes.Emergency);

						Preferences.Remove(PreferencesService.Items.collars.ToString());
						Preferences.Set(PreferencesService.Items.collars.ToString(), JsonConvert.SerializeObject(collars));
					}
				}
			}
			catch (Exception e)
			{
				logger.Error("SharedCollarDataStore - UpdateItemConfig: " + e.Message);
			}
		}
	}
}
