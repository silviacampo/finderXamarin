using System;
using System.Collections.Generic;
using System.Text;
using testXamarin.BLEModels.Packet;

namespace testXamarin.BLEModels
{
    public class ConnectedBaseDevice
    {
		public string HWId { get; set; }
		public List<MessageToBase> MessagesToSend { get; set; }
		public DateTime LastMessageSent { get; set; }
	}
}
