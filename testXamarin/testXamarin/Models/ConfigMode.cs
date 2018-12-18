using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace testXamarin.Models
{
	public class ConfigMode
	{
		[JsonProperty(PropertyName = "t")]
		public ConfigModeTypes Type { get; set; }

		[JsonProperty(PropertyName = "cn")]
		public byte CollarNumber { get; set; }

		[JsonProperty(PropertyName = "c")]
		public byte[] Config { get; set; }
	}

	public enum ConfigModeTypes
	{
		Normal = 0,
		Emergency = 1,
		VeryActive = 2,
		Active = 3,
		Lazy = 4,
		VeryLazy = 5
	}
}
