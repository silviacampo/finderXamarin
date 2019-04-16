using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using testXamarin.Models;
using testXamarin.Services;
using Xamarin.Forms;

namespace testXamarinXUnitTest
{
	internal class MockWebSocketService : IWebSocketService
	{
		private ILoginDataStore loginDataStore;

		public MockWebSocketService(ILoginDataStore loginDataStore)
		{
			this.loginDataStore = loginDataStore;
		}

		public bool Network { get; set; }
		public bool ConnectionOpen { get; set; }
		public bool Offline { get; set; }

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
			//https://stackoverflow.com/questions/19846507/return-taskbool-instantly
			return Task.FromResult(ConnectionOpen);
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

		public void SendBases(List<Base> b)
		{
			MessagingCenter.Send<IWebSocketService, List<Base>>(this, MessagingCenterService.Items.StoreBases.ToString(), b);
		}

		internal void SendBase(Base b)
		{
			MessagingCenter.Send<IWebSocketService, Base>(this, MessagingCenterService.Items.NewBase.ToString(), b);
		}

		internal void SendBaseCore(BaseCore b)
		{
			MessagingCenter.Send<IWebSocketService, BaseCore>(this, MessagingCenterService.Items.UpdateBaseCore.ToString(), b);
		}

		public void SendBaseStatus(BaseStatus b)
		{
			MessagingCenter.Send<IWebSocketService, BaseStatus>(this, MessagingCenterService.Items.UpdateBaseStatus.ToString(), b);
		}

		public void SendCollars(List<Collar> b)
		{
			MessagingCenter.Send<IWebSocketService, List<Collar>>(this, MessagingCenterService.Items.StoreCollars.ToString(), b);
		}

		internal void SendCollar(Collar b)
		{
			MessagingCenter.Send<IWebSocketService, Collar>(this, MessagingCenterService.Items.NewCollar.ToString(), b);
		}

		internal void SendCollarCore(CollarCore b)
		{
			MessagingCenter.Send<IWebSocketService, CollarCore>(this, MessagingCenterService.Items.UpdateCollarCore.ToString(), b);
		}

		internal void SendCollarStatus(CollarStatus b)
		{
			MessagingCenter.Send<IWebSocketService, CollarStatus>(this, MessagingCenterService.Items.UpdateCollarStatus.ToString(), b);
		}

		public bool HasServerDown()
		{
			throw new NotImplementedException();
		}

        public Task StopAsync()
        {
            throw new NotImplementedException();
        }

        public void StartCheckingConnectivity()
        {
            throw new NotImplementedException();
        }

		public bool ReConnect(string username, string password, bool away)
		{
			throw new NotImplementedException();
		}

		public void ResetDeviceInfo(string username)
		{
			throw new NotImplementedException();
		}

		public bool IsOffline()
		{
			return Offline;
		}
	}
}