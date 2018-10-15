using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using testXamarin.Models;

namespace testXamarin.Services
{
    public interface IGPSService
    {
		void Start();
		void Stop();
		Task<GPSPoint> GetLastLocation();
		double CalculateDistance(GPSPoint point1, GPSPoint point2);
	}
}
