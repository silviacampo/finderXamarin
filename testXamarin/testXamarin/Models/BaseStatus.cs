using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace testXamarin.Models
{
    public class BaseStatus
    {
		[JsonProperty(PropertyName = "bn")]
		public byte BaseNumber { get; set; }
		[JsonProperty(PropertyName = "co")]
		public bool IsConnected { get; set; }
		[JsonProperty("cot")]
		public string ConnectedTo { get; set; }
		[JsonProperty(PropertyName = "pl")]
		public bool IsPlugged { get; set; }
		[JsonProperty(PropertyName = "ch")]
		public bool IsCharging { get; set; }
		[JsonProperty(PropertyName = "bt")]
		public int Battery { get; set; }
		[JsonProperty(PropertyName = "hbt")]
		public bool HasBattery { get; set; }
		[JsonProperty(PropertyName = "r")]
		public int Radio { get; set; }
	}
}
