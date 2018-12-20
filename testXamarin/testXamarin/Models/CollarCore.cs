using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace testXamarin.Models
{
    public class CollarCore
    {
		[JsonProperty(PropertyName = "cn")]
		public byte CollarNumber { get; set; }
		[JsonProperty(PropertyName = "n")]
		public string Name { get; set; }
		[JsonProperty(PropertyName = "l")]
		[JsonConverter(typeof(BoolConverter))]
		public bool IsLost { get; set; }
	}
}
