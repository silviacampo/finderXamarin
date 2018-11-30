using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace testXamarin.Models
{
	public class Packet
	{
		[JsonProperty(PropertyName = "d")]
		public byte[] Data { get; set; }

		[JsonProperty(PropertyName = "hw")]
		public string HWId { get; set; }
	}
}
