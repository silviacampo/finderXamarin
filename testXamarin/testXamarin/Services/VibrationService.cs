using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Essentials;

namespace testXamarin.Services
{
    public class VibrationService: IVibrationService
	{
		protected static ILogger logger;

		public VibrationService(ILogManager logManager)
		{
			logger = logManager.GetLog();
		}

		//ios: only when device is set to "Vibrate on ring"
		public void Vibrate() {
			try
			{
				// Use default vibration length
				var duration = TimeSpan.FromSeconds(GlobalService.Vibration_Short_Delay);
				Vibration.Vibrate(duration);
			}
			catch (FeatureNotSupportedException ex)
			{
				// Feature not supported on device
				logger.Error("VibrationService - Vibrate: " + ex.Message);
			}
			catch (Exception ex)
			{
				// Other error has occurred.
				logger.Error("VibrationService - Vibrate: " + ex.Message);
			}
		}
		//not ios
		public void VibrateLong() {
			try
			{
				// Or use specified time
				var duration = TimeSpan.FromSeconds(GlobalService.Vibration_Long_Delay);
				Vibration.Vibrate(duration);
			}
			catch (FeatureNotSupportedException ex)
			{
				// Feature not supported on device
				logger.Error("VibrationService - VibrateLong: " + ex.Message);
				Vibrate();
			}
			catch (Exception ex)
			{
				// Other error has occurred.
				logger.Error("VibrationService - VibrateLong: " + ex.Message);
			}
		}
		//not ios
		public void Cancel() {
			try
			{
				Vibration.Cancel();
			}
			catch (FeatureNotSupportedException ex)
			{
				// Feature not supported on device
				logger.Error("VibrationService - Cancel: " + ex.Message);
			}
			catch (Exception ex)
			{
				// Other error has occurred.
				logger.Error("VibrationService - Cancel: " + ex.Message);

			}
		}
    }
}
