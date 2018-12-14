using testXamarin.Services;

namespace testXamarinXUnitTest
{
	internal class MockDownloadFileService : IDownloadFileService
	{
		public string BuildFileDownloadFilename(string filename, string extension, byte versionMajor, byte versionMinor, byte versionBuild, byte versionRevision)
		{
			throw new System.NotImplementedException();
		}

		public string BuildFileDownloadPath(string type, string filename)
		{
			throw new System.NotImplementedException();
		}

		public string DownloadFile(string serverurl)
		{
			throw new System.NotImplementedException();
		}
	}
}