using System;
using System.Collections.Generic;
using System.Text;

namespace testXamarin.Services
{
	public interface IBLEService: IBaseComService
	{
		bool IsScanning();
		bool IsEnabled();
	}
}
