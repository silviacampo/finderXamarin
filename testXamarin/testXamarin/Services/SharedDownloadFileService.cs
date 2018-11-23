using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace testXamarin.Services
{
    class SharedDownloadFileService: IDownloadFileService
	{
		public string DownloadFile(string serverurl)
		{
			var index = (serverurl.IndexOf("filename") + 9);
			var length = serverurl.Length - index;
			string filename = serverurl.Substring(index, length);

			System.Net.WebClient webClient = new System.Net.WebClient();
			try
			{
				string path = "";
				//https://github.com/SimonSimCity/Xamarin-CrossDownloadManager
				var test = FileSystem.AppDataDirectory;
				string test1 = Android.OS.Environment.DirectoryDownloads;

				if (Device.RuntimePlatform == Device.Android)
				{
					// Path.Combine(ApplicationContext.GetExternalFilesDir(Android.OS.Environment.DirectoryDownloads).AbsolutePath, "test.txt");
					path = Path.Combine(FileSystem.AppDataDirectory, Android.OS.Environment.DirectoryDownloads, filename);
				}
				else if (Device.RuntimePlatform == "WPF") {
					//string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "mgaoffline.ubx");
					path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), filename);
				}
				else if (Device.RuntimePlatform == Device.iOS)
				{
					//string path = path = Path.Combine(Environment.GetFolderPath (Environment.SpecialFolder.MyDocuments), "mgaoffline.ubx");
					path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), filename);
				}
				webClient.DownloadFile(GlobalService.domainURL + serverurl, path);
				return path;
			}
			catch (Exception ex) {
				var test = ex.Message;
				return "";
			}
		}
    }
}
