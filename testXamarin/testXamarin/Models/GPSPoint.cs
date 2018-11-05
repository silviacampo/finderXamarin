using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace testXamarin.Models
{
   public class GPSPoint
    {
		public GPSPoint()
		{
		}

		[JsonProperty(PropertyName = "cn")]
		public byte CollarNumber { get; set; }
		[JsonProperty(PropertyName = "la")]
		public double Latitude { get; set; }
		[JsonProperty(PropertyName = "lo")]
		public double Longitude { get; set; }
		[JsonProperty(PropertyName = "d")]
		[JsonConverter(typeof(Newtonsoft.Json.Converters.UnixDateTimeConverter))]
		public DateTime CreatedDate { get; set; }
    }
}
