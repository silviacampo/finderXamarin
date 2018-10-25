using System;
using System.Collections.Generic;
using System.Text;

namespace testXamarin.BLEModels
{
    public class Collar
	{
		public byte CollarNumber { get; set; }
		public string HWId { get; set; }
		public byte BaseNumber { get; set; }
		public bool IsConnected { get; set; }
		public bool IsGPSConnected { get; set; }
		public int Battery { get; set; }
		public int Radio { get; set; }

		public static Collar FromModelCollar(Models.Collar collar)
		{
			Collar c = new Collar
			{
				CollarNumber = collar.CollarNumber,
				HWId = collar.HWId,
				BaseNumber = collar.BaseNumber,
				IsConnected = collar.IsConnected,
				IsGPSConnected = collar.IsGPSConnected,
				Battery = collar.Battery,
				Radio = collar.Radio
			};
			return c;
		}
	}
}
