using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace testXamarin.Services
{
	public class CompassService: ICompassService
    {
		// Set speed delay for monitoring changes.
		SensorSpeed speed = SensorSpeed.Normal;
		private static ILogger logger;

		public CompassService(ILogManager logManager) {
			logger = logManager.GetLog();
		}

		public void Start() {
			try
			{
                //for android
                try {
                    Compass.ApplyLowPassFilter = true;
                } catch (Exception e) {
					logger.Error("CompassService -  ApplyLowPassFilter: " + e.Message);
				}
				

				if (!Compass.IsMonitoring)
				{
					Compass.Start(speed);
				}
				Compass.ReadingChanged += Compass_ReadingChanged;
			}
			catch (FeatureNotSupportedException fnsEx)
			{
				MessagingCenter.Send<ICompassService, string>(this, MessagingCenterService.Items.UpdateCompass.ToString(),MessagingCenterService.Responses.FeatureNotSupported.ToString());
				logger.Error("Compass Feature not supported: " + fnsEx.Message);
			}
			catch (Exception ex)
			{
				logger.Error("Compass Error: " + ex.Message);
			}
		}

		private void Compass_ReadingChanged(object sender, CompassChangedEventArgs e)
		{
			//Reading from 0 to 360
			var data = e.Reading;
			logger.Debug($"Compass Reading: {data.HeadingMagneticNorth} degrees");
			MessagingCenter.Send<ICompassService, string>(this, MessagingCenterService.Items.UpdateCompass.ToString(), data.HeadingMagneticNorth.ToString());
		}

		public void Stop() {
			try
			{
				if (Compass.IsMonitoring)
					Compass.Stop();
			}
			catch (FeatureNotSupportedException fnsEx)
			{
				MessagingCenter.Send<ICompassService, string>(this, MessagingCenterService.Items.UpdateCompass.ToString(), MessagingCenterService.Responses.FeatureNotSupported.ToString());
				logger.Error("Compass Feature not supported: " + fnsEx.Message);
			}
			catch (Exception ex)
			{
				logger.Error("Compass Error: " + ex.Message);
			}
		}
	}
}
