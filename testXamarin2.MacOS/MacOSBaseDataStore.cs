using System;
using System.Collections.Generic;
using System.Linq;
using CoreFoundation;
using Newtonsoft.Json;
using testXamarin.MacOS;
using testXamarin.Models;
using testXamarin.Services;
using Xamarin.Forms;

[assembly: Dependency(typeof(MacOSBaseDataStore))]
namespace testXamarin.MacOS
{
	public class MacOSBaseDataStore : IDataStore<Base>
	{
		public MacOSBaseDataStore()
		{
		}

		public IEnumerable<Base> GetItemsAsync(bool forceRefresh = false)
		{
			var strBases = CFPreferences.GetAppValue(PreferencesService.Items.bases.ToString()).ToString() ?? String.Empty;
			List<Base> bases = new List<Base>();
			if (!string.IsNullOrEmpty(strBases))
			{
				bases = JsonConvert.DeserializeObject<List<Base>>(strBases);
			}
			return bases;
		}

		public void StoreItems(string Text)
		{
			CFPreferences.SetAppValue(PreferencesService.Items.bases.ToString(), Text);
		}

		public void InsertItem(string Text)
		{			
			try
			{
				List<Base> bases = JsonConvert.DeserializeObject<List<Base>>(CFPreferences.GetAppValue(PreferencesService.Items.bases.ToString()).ToString() ?? string.Empty);
				Base b = JsonConvert.DeserializeObject<Base>(Text);
				bases.Add(b);
                try
                {
                    CFPreferences.RemoveAppValue(PreferencesService.Items.bases.ToString());
                }
                catch (Exception ex)
                {
                    
                }
				CFPreferences.SetAppValue(PreferencesService.Items.bases.ToString(), JsonConvert.SerializeObject(bases));
			}
			catch (Exception e) { }
			
		}

		public void UpdateItemStatus(string text)
		{
			try
			{
				List<Base> bases = JsonConvert.DeserializeObject<List<Base>>(CFPreferences.GetAppValue(PreferencesService.Items.bases.ToString()).ToString() ?? string.Empty);
				BaseStatus b = JsonConvert.DeserializeObject<BaseStatus>(text);
				Base found = bases.FirstOrDefault(c => c.BaseNumber == b.BaseNumber);
				found.IsConnected = b.IsConnected;
				found.ConnectedTo = b.ConnectedTo;
				found.IsCharging = b.IsCharging;
				found.IsPlugged = b.IsPlugged;
				found.HasBattery = b.HasBattery;
				found.Battery = b.Battery;
				found.Radio = b.Radio;

                try
                {
                    CFPreferences.RemoveAppValue(PreferencesService.Items.bases.ToString());
                }
                catch (Exception ex)
                {

                }
				CFPreferences.SetAppValue(PreferencesService.Items.bases.ToString(), JsonConvert.SerializeObject(bases));
			}
			catch (Exception e) { }
		}

		public void UpdateItemCore(string text)
		{
            try
            {
                List<Base> bases = JsonConvert.DeserializeObject<List<Base>>(CFPreferences.GetAppValue(PreferencesService.Items.bases.ToString()).ToString() ?? string.Empty);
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
                try
                {
                    CFPreferences.RemoveAppValue(PreferencesService.Items.bases.ToString());
                }
                catch (Exception ex)
                {

                }
				CFPreferences.SetAppValue(PreferencesService.Items.bases.ToString(), JsonConvert.SerializeObject(bases));
			}
			catch (Exception e) { }
		}

		public void RemoveItem(int number)
		{
			try
			{
				List<Base> bases = JsonConvert.DeserializeObject<List<Base>>(CFPreferences.GetAppValue(PreferencesService.Items.bases.ToString()).ToString() ?? string.Empty);
				if (bases != null)
				{
					Base found = bases.FirstOrDefault(c => c.BaseNumber == number);
					if (found != null)
					{
						bases.Remove(found);
					}
				}
                try
                {
                    CFPreferences.RemoveAppValue(PreferencesService.Items.bases.ToString());
                }
                catch (Exception ex)
                {

                }
				CFPreferences.SetAppValue(PreferencesService.Items.bases.ToString(), JsonConvert.SerializeObject(bases));
			}
			catch (Exception e) { }
		}

		public void RemoveItems()
		{
			CFPreferences.RemoveAppValue(PreferencesService.Items.bases.ToString()); 
		}

        public void UpdateItemConfig(int number, ConfigModeTypes type)
        {
            try
            {
                List<Base> bases = JsonConvert.DeserializeObject<List<Base>>(CFPreferences.GetAppValue(PreferencesService.Items.bases.ToString()).ToString() ?? string.Empty);
                if (bases != null)
                {
                    Base found = bases.FirstOrDefault(c => c.BaseNumber == number);
                    if (found != null)
                    {
                        try
                        {
                            CFPreferences.RemoveAppValue(PreferencesService.Items.bases.ToString());
                        }
                        catch (Exception ex)
                        {

                        }
                        CFPreferences.SetAppValue(PreferencesService.Items.bases.ToString(), JsonConvert.SerializeObject(bases));
                    }
                }
            }
            catch (Exception e) { }
        }
    }
}
