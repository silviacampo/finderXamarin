using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Essentials;

namespace testXamarin.Services
{
    public class VibrationService
    {
		//ios: only when device is set to "Vibrate on ring"
		public static void Vibrate() {
			try
			{
				// Use default vibration length
				var duration = TimeSpan.FromSeconds(GlobalService.Vibration_Short_Delay);
				Vibration.Vibrate(duration);
			}
			catch (FeatureNotSupportedException ex)
			{
				// Feature not supported on device
			}
			catch (Exception ex)
			{
				// Other error has occurred.
			}
		}
		//not ios
		public static void VibrateLong() {
			try
			{
				// Or use specified time
				var duration = TimeSpan.FromSeconds(GlobalService.Vibration_Long_Delay);
				Vibration.Vibrate(duration);
			}
			catch (FeatureNotSupportedException ex)
			{
				// Feature not supported on device
				Vibrate();
			}
			catch (Exception ex)
			{
				// Other error has occurred.
			}
		}
		//not ios
		public static void Cancel() {
			try
			{
				Vibration.Cancel();
			}
			catch (FeatureNotSupportedException ex)
			{
				// Feature not supported on device
			}
			catch (Exception ex)
			{
				// Other error has occurred.
			}
		}
    }
}
