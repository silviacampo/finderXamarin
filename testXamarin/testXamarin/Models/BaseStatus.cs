using System;
using System.Collections.Generic;
using System.Text;

namespace testXamarin.Models
{
    public class BaseStatus
    {
		public byte BaseNumber { get; set; }

		public bool IsConnected { get; set; }
		public string ConnectedTo { get; set; }
		public bool IsPlugged { get; set; }
		public bool IsCharging { get; set; }
		public int Battery { get; set; }
		public bool HasBattery { get; set; }
		public int Radio { get; set; }
	}
}
