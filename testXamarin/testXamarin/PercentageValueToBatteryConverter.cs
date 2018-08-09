using System;
using Xamarin.Forms;

namespace testXamarin
{
 	public class PercentageValueToBatteryConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
		{
			int Length = Int32.Parse(value.ToString().ToLower());
			int range = Length / 25;
			switch (range)
			{
				case 0:
					return "&#xf244;";					
				case 1:
					return "&#xf243;";
				case 2:
					return "&#xf242;";
				case 3:
					return "&#xf241;";
			}
			return "&#xf240;";
		}

		public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
		{
			// You probably don't need this, this is used to convert the other way around
			throw new NotImplementedException();
		}
	}
}
