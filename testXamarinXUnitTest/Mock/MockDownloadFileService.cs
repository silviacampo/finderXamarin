using testXamarin.Services;

namespace testXamarinXUnitTest
{
	internal class MockDownloadFileService : IDownloadFileService
	{
		public string DownloadFile(string serverurl)
		{
			throw new System.NotImplementedException();
		}
	}
}