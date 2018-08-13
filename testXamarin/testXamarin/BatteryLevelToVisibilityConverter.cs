using System;
using Xamarin.Forms;

namespace testXamarin
{
	class BatteryLevelToVisibilityConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
		{
			int Length = Int32.Parse(value.ToString().ToLower());
			int range = Length / 25;
			switch (range)
			{
				case 0:
					return parameter.ToString() == "&#xf244;";
				case 1:
					return parameter.ToString() == "&#xf243;";
				case 2:
					return parameter.ToString() == "&#xf242;";
				case 3:
					return parameter.ToString() == "&#xf241;";
			}
			return parameter.ToString() == "&#xf240;";
		}

		public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
		{
			// You probably don't need this, this is used to convert the other way around
			throw new NotImplementedException();
		}
	}
}

