using testXamarin.Services;

namespace testXamarinXUnitTest
{
	internal class MockDeviceInfoDataStore : IDeviceInfoDataStore
	{
		private string _guid;

		public MockDeviceInfoDataStore(string guid)
		{
			this._guid = guid;
		}

		public string GetId()
		{
			return _guid;
		}

		public void StoreId(string guid)
		{
			_guid = guid;
		}
	}
}