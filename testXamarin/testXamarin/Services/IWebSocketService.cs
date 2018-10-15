using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using testXamarin.Models;

namespace testXamarin.Services
{
    public interface IWebSocketService
    {
		bool HasServerDown();

		void Start();
		Task StopAsync();
		Task<bool> OpenConnection(string u, string p);
		void SendMessageAsync(string message);
		bool HasNetworkAccess();
		bool HasConnectionOpen();
		void SendBaseStatus(BaseStatus b);
		void SendCollarConnected(Collar c);
		void SendConnectedDeviceInfo();
		void StartCheckingConnectivity();
		bool ReConnect(string username, string password, bool away);
	}
}
