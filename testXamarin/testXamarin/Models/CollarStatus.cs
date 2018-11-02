using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace testXamarin.Models
{
    public class CollarStatus
    {
		[JsonProperty(PropertyName = "cn")]
		public byte CollarNumber { get; set; }
		[JsonProperty(PropertyName = "co")]
		public bool IsConnected { get; set; }
		[JsonProperty("cot")]
		public string ConnectedTo { get; set; }
		[JsonProperty(PropertyName = "gps")]
		public bool IsGPSConnected { get; set; }
		[JsonProperty(PropertyName = "bt")]
		public int Battery { get; set; }
		[JsonProperty(PropertyName = "r")]
		public int Radio { get; set; }
	}
}
