using System;
using System.Collections.Generic;
using System.Text;

namespace testXamarin.Services
{
    public interface IDeviceInfoDataStore
    {
		void StoreId(string guid);
		string GetId();
	}
}
