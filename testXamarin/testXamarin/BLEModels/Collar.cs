using System;
using System.Collections.Generic;

namespace testXamarin.BLEModels
{
	public class Collar
	{
		public byte CollarNumber { get; set; }
		public uint HWId { get; set; }
		public byte BaseNumber { get; set; }
		public bool IsConnected { get; set; }
		public bool IsGPSConnected { get; set; }
		public int Battery { get; set; }
		public int Radio { get; set; }

		public List<RadioStrength> RadioStrengths { get; set; }

		public DateTime LastMessage { get; set; }

		public static Collar FromModelCollar(Models.Collar collar)
		{
			Collar c = new Collar
			{
				CollarNumber = collar.CollarNumber,
				HWId = Parser.StripNonNumeric(collar.HWId),
				BaseNumber = collar.BaseNumber,
				IsConnected = collar.IsConnected,
				IsGPSConnected = collar.IsGPSConnected,
				Battery = collar.Battery,
				Radio = collar.Radio
			};
			return c;
		}
	}

	public class RadioStrength
	{
		public byte BaseNumber { get; set; }
		public int CollarRadio { get; set; }
		public int BaseRadio { get; set; }

	}
}
