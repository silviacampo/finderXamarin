using System;
using System.Linq;

namespace testXamarin.BLEModels
{
	public class Parser
	{
		public static uint StripNonNumeric(string str)
		{
			try
			{
				return uint.Parse(new string(str.Where(c => (Char.IsDigit(c))).ToArray()));
			}
			catch
			{
				return 0;
			}
		}
	}
}
