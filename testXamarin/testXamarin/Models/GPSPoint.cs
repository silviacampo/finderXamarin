using System;
using System.Collections.Generic;
using System.Text;

namespace testXamarin.Models
{
   public class GPSPoint
    {
		public GPSPoint()
		{
		}

		public double Latitude { get; set; }
		public double Longitude { get; set; }
		public DateTime CreatedDate { get; set; }
    }
}
