using System;
using System.Text;
using Xamarin.Forms;

namespace testXamarin
{
	public class BatteryLevelToVisibilityConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
		{
			int Length = Int32.Parse(value.ToString().ToLower());
			int range = Length / 25;
			var label = parameter as Label;
			string labelText = label.Text;

			byte[] encodedBytes = Encoding.UTF8.GetBytes(labelText);

			// convert them into unicode bytes.
			byte[] unicodeBytes = Encoding.Convert(Encoding.UTF8, Encoding.Unicode, encodedBytes);

			switch (range)
			{
				case 0:
					return labelText == "&#xf244;";
				case 1:
					return labelText == "&#xf243;";
				case 2:
					return labelText == "&#xf242;";
				case 3:
					return labelText == "&#xf241;";
			}
			return labelText == "&#xf240;";
		}

		public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
		{
			// You probably don't need this, this is used to convert the other way around
			throw new NotImplementedException();
		}
	}
}

