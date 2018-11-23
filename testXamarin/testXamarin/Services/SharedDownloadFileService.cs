using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Xamarin.Forms;

namespace testXamarin.Services
{
    class SharedDownloadFileService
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
				if (Device.RuntimePlatform == Device.Android)
				{
					//string path = Path.Combine(ApplicationContext.GetExternalFilesDir(Android.OS.Environment.DirectoryDownloads).AbsolutePath, "test.txt");
					path = "/storage/emulated/0/Android/data/com.companyname.testXamarin/files/Download/" + filename;
				}
				else if (Device.RuntimePlatform == "WPF") {
					//string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "mgaoffline.ubx");
					path = "C: \\Users\\scampo\\Documents\\mgaoffline.ubx";
				}
				else if (Device.RuntimePlatform == Device.iOS)
				{
					//string path = path = Path.Combine(Environment.GetFolderPath (Environment.SpecialFolder.MyDocuments), "mgaoffline.ubx");
					path = "C: \\Users\\scampo\\Documents\\mgaoffline.ubx";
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
