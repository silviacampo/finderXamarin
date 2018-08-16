using System;
using System.Collections.Generic;
using System.Text;
using testXamarin.Models;
using Xamarin.Forms;

namespace testXamarin
{
	class MyDataTemplateSelector : Xamarin.Forms.DataTemplateSelector
	{
		public MyDataTemplateSelector()
		{
			// Retain instances!
			//this.incomingDataTemplate = new DataTemplate(typeof(IncomingViewCell));
			//this.outgoingDataTemplate = new DataTemplate(typeof(OutgoingViewCell));
		}

		protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
		{
			var messageVm = item as WebSocketMessage;
			if (messageVm == null)
				return null;
			//return messageVm.IsIncoming ? this.incomingDataTemplate : this.outgoingDataTemplate;
			return null;
		}

		//private readonly DataTemplate incomingDataTemplate;
		//private readonly DataTemplate outgoingDataTemplate;
	}
}
