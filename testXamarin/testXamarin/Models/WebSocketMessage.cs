using System;
using System.Collections.Generic;
using System.Text;

namespace testXamarin.Models
{
    class WSMessage
    {
		public string Text { get; set; }
		public DateTime MessagDateTime { get; set; }

		public bool IsIncoming => UserId == "system";

		public string UserId { get; set; }

		public WSMessageType Type { get; set; }
	}

	public enum WSMessageType
	{
		None = 0,
		Base = 1,
		Collar = 2,
		Bases = 3,
		Collars = 4,
		DeviceInfo = 5,
		LastGPS = 6,
		TrackingInfo = 7,
		DeletedBase = 8,
		DeletedCollar = 9,
		BaseCore = 10,
		CollarCore = 11,
		BaseStatus = 12,
		CollarStatus = 13,
		DiscoverBases = 14,
		DeviceBanned = 15
	}
}
//{"Text":"DeviceBanned","MessagDateTime":"2018-11-01T13:58:05.6234109+00:00","IsIncoming":true,"UserId":"system","Type":15}
