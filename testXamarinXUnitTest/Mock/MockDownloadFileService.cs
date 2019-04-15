using testXamarin.BLEModels.Packet;
using testXamarin.Services;

namespace testXamarinXUnitTest
{
	public class MockDownloadFileService : IDownloadFileService
	{
		public string BuildFileName(FileDescriptorType FileType, byte VersionMayor, byte VersionMinor, byte VersionBuild, byte VersionRevision)
		{
			throw new System.NotImplementedException();
		}

		public string BuildFilePath(string type, string filename)
		{
			throw new System.NotImplementedException();
		}

		public string DownloadFile(string serverurl)
		{
			throw new System.NotImplementedException();
		}
	}
}