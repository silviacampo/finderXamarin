using Newtonsoft.Json;

namespace testXamarin.Models
{
	public class File
	{
		[JsonProperty(PropertyName = "t")]
		public int Type { get; set; }

		[JsonProperty(PropertyName = "f")]
		public string Filename { get; set; }
	}

}
