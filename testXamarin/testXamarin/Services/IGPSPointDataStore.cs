using System;
using System.Collections.Generic;
using System.Text;
using testXamarin.Models;

namespace testXamarin.Services
{
    public interface IGPSPointDataStore
    {
		void StorePoint(GPSPoint point);
		GPSPoint GetPoint();
	}
}
