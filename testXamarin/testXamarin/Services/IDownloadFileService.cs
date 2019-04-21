using System;
using System.Collections.Generic;
using System.Text;

namespace testXamarin.Services
{
    public interface IDownloadFileService
    {
		string DownloadFile(string serverurl);
		string BuildFileName(BLEModels.Packet.FileDescriptorType FileType, byte VersionMayor, byte VersionMinor, byte VersionBuild, byte VersionRevision);
		string BuildFilePath(string type, string filename);
	}
}
