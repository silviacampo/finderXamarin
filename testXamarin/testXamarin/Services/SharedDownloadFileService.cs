using System;
using System.IO;
using Xamarin.Forms;

namespace testXamarin.Services
{
	class SharedDownloadFileService : IDownloadFileService
	{
		public string DownloadFile(string serverurl)
		{
			var index = (serverurl.IndexOf("filename") + 9);
			var length = serverurl.Length - index;
			string filename = serverurl.Substring(index, length);

			var index1 = (serverurl.IndexOf("type") + 5);
			var length1 = (serverurl.IndexOf("&")) - index1;
			string type = serverurl.Substring(index1, length1);

			System.Net.WebClient webClient = new System.Net.WebClient();
			try
			{
				string path = "";
				if (Device.RuntimePlatform == Device.Android)
				{
					//path = Path.Combine(Xamarin.Essentials.FileSystem.AppDataDirectory, Android.OS.Environment.DirectoryDownloads, type, filename);
					path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), type, filename);
				}
				else if (Device.RuntimePlatform == Device.UWP)
				{
					path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), type, filename);
				}
				else if (Device.RuntimePlatform == "WPF")
				{
					path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), type, filename);
				}
				else if (Device.RuntimePlatform == Device.iOS)
				{
					path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), type, filename);
				}
				else if (Device.RuntimePlatform == Device.macOS)
				{
					path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), type, filename);
				}

				if (!File.Exists(path))
				{
					FileInfo file = new FileInfo(path);
					file.Directory.Create();
					webClient.DownloadFile(GlobalService.domainURL + serverurl, path);
					return path;
				}
				else
				{
					return "";
				}
				
			}
			catch (Exception ex)
			{
			 	var test = ex.Message;
				return "";
			}
		}
	}
}
