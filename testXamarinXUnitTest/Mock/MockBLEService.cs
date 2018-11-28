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

		public bool IsEnabled()
		{
			throw new NotImplementedException();
		}

		public bool IsScanning()
		{
			return true;
		}

		public void Start()
		{

		}

		public void Stop()
		{
			
		}

		public void WSSConnected(bool v)
		{
			throw new NotImplementedException();
		}
	}
}
