using System;
using System.Collections.Generic;
using System.Text;

namespace testXamarin.Services
{
    public interface IDownloadFileService
    {
		string DownloadFile(string serverurl);
	}
}
