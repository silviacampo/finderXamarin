using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Essentials;

namespace testXamarin.Services
{
    public class WebSocketService
    {
		public static bool ConnectionOpen() {
			var current = Connectivity.NetworkAccess;

			if (current == NetworkAccess.Internet)
			{
				// Connection to internet is available
			}
			return false;
		}

		//can open connection if can login
		public static bool OpenConnection(string username, string password) {
			return true;
		}



    }
}
