using System;
using System.Collections.Generic;
using System.Text;
using testXamarin.Services;

namespace testXamarinXUnitTest
{
	class MockBLEService : IBLEService
	{
		public MockBLEService()
		{
		}

		public string IsScanning()
		{
			throw new NotImplementedException();
		}

		public void Start()
		{
			throw new NotImplementedException();
		}

		public void Stop()
		{
			throw new NotImplementedException();
		}

		public void WSSConnected(bool v)
		{
			throw new NotImplementedException();
		}
	}
}
