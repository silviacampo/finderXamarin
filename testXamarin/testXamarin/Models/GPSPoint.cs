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
//        [JsonProperty(PropertyName = "va")]
//        public bool GpsValid { get; set; }         //Invalid GPS if false
        [JsonProperty(PropertyName = "en")]
        public bool Encripted { get; set; }     //Encripted Lat/Long using private key from collar
//        [JsonProperty(PropertyName = "ac")]
//        public int ActivityLevel { get; set; } //Average Activity from accelerometer, from 0 to 15 (TODO: aprox distance?)
        [JsonProperty(PropertyName = "er")]
        public byte GpsError { get; set; }      //aprox GPS error in mts (can use to draw a bubble)
        [JsonProperty(PropertyName = "st")]
        public byte GpsSatellites { get; set; } //Number of active satellites used by the GPS (need 3~4 to have Gps lock, the more the better)

    }
}
