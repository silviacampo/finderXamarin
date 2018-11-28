using System;
using System.Collections.Generic;
using System.Text;

namespace testXamarin.Services
{
	public interface IBLEService: IBaseComService
	{
		void Start();
		void Stop();
		void WSSConnected(bool v);
		bool IsScanning();
		bool IsEnabled();
	}
}
