using System;
using System.Collections.Generic;
using System.Text;

namespace testXamarin.Services
{
	public interface IVibrationService
	{
		void Vibrate();
		void VibrateLong();
		void Cancel();
	}
}
