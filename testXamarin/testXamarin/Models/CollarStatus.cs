using System;
using System.Collections.Generic;
using System.Text;

namespace testXamarin.Models
{
    public class CollarStatus
    {
		public byte CollarNumber { get; set; }

		public bool IsConnected { get; set; }
		public string ConnectedTo { get; set; }
		public bool IsGPSConnected { get; set; }
		public int Battery { get; set; }
		public int Radio { get; set; }
	}
}
