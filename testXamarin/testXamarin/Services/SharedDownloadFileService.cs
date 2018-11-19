using System;
using System.Collections.Generic;
using System.Text;

namespace testXamarin.Services
{
    class SharedDownloadFileService
    {
		public void DownloadFile()
		{
			System.Net.WebClient webClient = new System.Net.WebClient();
			try
			{
				webClient.DownloadFile(GlobalService.gpsFileURL, "/sdcard/download/Test.ubx");
			}
			catch (Exception ex) {
				var test = ex.Message;
			}
		}
    }
}
