using System.Threading.Tasks;
using testXamarin.Models;
using testXamarin.Services;

namespace testXamarinXUnitTest
{
	internal class MockWebSocketService : IWebSocketService
	{
		private ISharedLoginDataStore loginDataStore;

		public MockWebSocketService(ISharedLoginDataStore loginDataStore)
		{
			this.loginDataStore = loginDataStore;
		}

		public bool Network { get; set; }
		public bool ConnectionOpen { get; set; }

		public bool HasConnectionOpen()
		{
			return ConnectionOpen;
		}

		public bool HasNetworkAccess()
		{
			return Network;
		}

		public Task<bool> OpenConnection(string u, string p)
		{
			return new Task<bool>(()=> ConnectionOpen);
		}

		public void SendBaseConnected(Base b)
		{
			throw new System.NotImplementedException();
		}

		public void SendCollarConnected(Collar c)
		{
			throw new System.NotImplementedException();
		}

		public void SendConnectedDeviceInfo()
		{
			throw new System.NotImplementedException();
		}

		public void SendMessageAsync(string message)
		{
			throw new System.NotImplementedException();
		}

		public void Start()
		{
			throw new System.NotImplementedException();
		}

		public void Stop()
		{
			throw new System.NotImplementedException();
		}
	}
}