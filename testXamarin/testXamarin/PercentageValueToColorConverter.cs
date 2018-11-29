using System;
using Xamarin.Forms;

namespace testXamarin
{
 	public class PercentageValueToColorConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
		{
			int Length = Int32.Parse(value.ToString().ToLower());
			int range = Length / 25;
			switch (range)
			{
				case 0:
					return "batteryempty.png";					
				case 1:
					return "batteryquarter.png";
				case 2:
					return "batteryhalf.png";
				case 3:
					return "batterythreequarters.png";
			}
			return "batteryfull.png";
		}

		public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
		{
			// You probably don't need this, this is used to convert the other way around
			throw new NotImplementedException();
		}
	}
}
