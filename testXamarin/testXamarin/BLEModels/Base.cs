using System;
using System.Collections.Generic;
using System.Text;

namespace testXamarin.BLEModels
{
    public class Base
	{
		public byte BaseNumber { get; set; }
		public uint HWId { get; set; } 
		public bool IsConnected { get; set; }
		public bool IsPlugged { get; set; }
		public bool IsCharging { get; set; }
		public int Battery { get; set; }
		public bool HasBattery { get; set; }
		public int Radio { get; set; }
		public string Name { get; set; }
		public List<Collar> Collars { get; set; }

		public DateTime LastMessage { get; set; }

		public static Base FromModelBase(Models.Base @base)
		{
			Base b = new Base
			{
				BaseNumber = @base.BaseNumber,
				HWId = Parser.StripNonNumeric(@base.HWId),
				IsConnected = @base.IsConnected,
				IsPlugged = @base.IsPlugged,
				IsCharging = @base.IsCharging,
				Battery = @base.Battery,
				HasBattery = @base.HasBattery,
				Radio = @base.Radio,
				Name = @base.Name
			};
			return b;
		}
	}
}
