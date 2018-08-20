using System;
using System.Collections.Generic;
using System.Text;

namespace testXamarin.Models
{
    class WebSocketMessage
    {
		public string Text { get; set; }
		public DateTime MessagDateTime { get; set; }

		public bool IsIncoming => UserId == "system";

		public string UserId { get; set; }

		public WebSocketMessageType Type { get; set; }
	}

	public enum WebSocketMessageType {
		Base
	}
}
