using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace testXamarin.Services
{
	public class CompassService
    {
		// Set speed delay for monitoring changes.
		SensorSpeed speed = SensorSpeed.UI;

		public void Start() {
			try
			{
				//for android
				//Compass.ApplyLowPassFilter = true;

				if (!Compass.IsMonitoring)
				{
					Compass.Start(speed);
				}
				Compass.ReadingChanged += Compass_ReadingChanged;
			}
			catch (FeatureNotSupportedException fnsEx)
			{
				// Feature not supported on device
			}
			catch (Exception ex)
			{
				// Some other exception has occurred
			}
		}

		private void Compass_ReadingChanged(object sender, CompassChangedEventArgs e)
		{
			//Reading from 0 to 360
			var data = e.Reading;
			//Console.WriteLine($"Reading: {data.HeadingMagneticNorth} degrees");
			MessagingCenter.Send<object, string>(this, MessagingCenterService.Items.UpdateCompass.ToString(), data.HeadingMagneticNorth.ToString());
			// Process Heading Magnetic North
		}

		public void Stop() {
			try
			{
				if (Compass.IsMonitoring)
					Compass.Stop();
			}
			catch (FeatureNotSupportedException fnsEx)
			{
				// Feature not supported on device
			}
			catch (Exception ex)
			{
				// Some other exception has occurred
			}
		}
	}
}
