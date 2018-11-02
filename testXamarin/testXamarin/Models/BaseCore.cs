using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace testXamarin.Models
{
    public class BaseCore
    {
		[JsonProperty(PropertyName = "bn")]
		public byte BaseNumber { get; set; }
		[JsonProperty(PropertyName = "n")]
		public string Name { get; set; }
	}
}
