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
		None = 0,
		Emergency = 1,
		Young = 2,
		Active = 3,
		Regular = 4,
		Lazy = 5,
		Mature = 6
	}
}
