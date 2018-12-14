using System;
using System.Collections.Generic;
using System.Text;

namespace testXamarin.Services
{
    public interface IDownloadFileService
    {
		string DownloadFile(string serverurl);
		string BuildFileDownloadFilename(string filename, string extension, byte versionMajor, byte versionMinor, byte versionBuild, byte versionRevision);
		string BuildFileDownloadPath(string type, string filename);
	}
}
