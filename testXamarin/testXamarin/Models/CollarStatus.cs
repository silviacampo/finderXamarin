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
		[JsonProperty(PropertyName = "bn")]
		public byte BaseNumber { get; set; }
		[JsonProperty(PropertyName = "co")]
		[JsonConverter(typeof(BoolConverter))]
		public bool IsConnected { get; set; }
		[JsonProperty("cot")]
		public string ConnectedTo { get; set; }
		[JsonProperty(PropertyName = "gps")]
		[JsonConverter(typeof(BoolConverter))]
		public bool IsGPSConnected { get; set; }
		[JsonProperty(PropertyName = "bt")]
		public int Battery { get; set; }
		[JsonProperty(PropertyName = "r")]
		public int Radio { get; set; }
	}
}
