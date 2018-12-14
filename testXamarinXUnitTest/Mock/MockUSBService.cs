using testXamarin.Models;
using testXamarin.Services;

namespace testXamarinXUnitTest
{
	internal class MockUSBService : IUSBService
	{
		public void LoadItems(IDataStore<Base> baseDataStore, IDataStore<Collar> collarDataStore, IDownloadFileService downloadFileService)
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