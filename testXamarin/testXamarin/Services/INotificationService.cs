using System;
using System.Collections.Generic;
using System.Text;

namespace testXamarin.Services
{
    public interface INotificationService
    {
		void ShowToast(string message);
		void ShowLongToast(string message);
	}
}
