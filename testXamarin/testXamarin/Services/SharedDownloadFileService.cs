using System;
using System.IO;
using System.Text;
using Xamarin.Forms;

namespace testXamarin.Services
{
	class SharedDownloadFileService : IDownloadFileService
	{
		public const string GPSFilename = "mgaoffline";
		public const string GPSExtension = "ubx";

		public const string CollarLoraUpdateFilename = "testfile";
		public const string CollarLoraUpdateExtension = "txt";

		public const string CollarGPSUpdateFilename = "testfile";
		public const string CollarGPSUpdateExtension = "txt";

		public const string CollarConfigFilename = "testfile";
		public const string CollarConfigExtension = "txt";

		public const string BaseLoraUpdateFilename = "testfile";
		public const string BaseLoraUpdateExtension = "txt";

		public const string BaseBLEUpdateFilename = "testfile";
		public const string BaseBLEUpdateExtension = "txt";

		public const string BaseConfigFilename = "testfile";
		public const string BaseConfigExtension = "txt";

		public string BuildFileDownloadFilename(string filename, string extension, byte versionMajor, byte versionMinor, byte versionBuild, byte versionRevision)
		{
			StringBuilder fullfilename = new StringBuilder();
			fullfilename.Append(filename);
			if (versionMajor > 0 || versionMinor > 0 || versionBuild > 0 || versionRevision > 0) {
				fullfilename.Append("-");
				fullfilename.Append(versionMajor);
				if (versionMinor > 0) {
					fullfilename.Append("_");
					fullfilename.Append(versionMinor);
				}
				if (versionBuild > 0)
				{
					fullfilename.Append("_");
					fullfilename.Append(versionBuild);
				}
				if (versionRevision > 0)
				{
					fullfilename.Append("_");
					fullfilename.Append(versionRevision);
				}
			}
			fullfilename.Append(".");
			fullfilename.Append(extension);
			return fullfilename.ToString();
		}

		public string BuildFileDownloadPath(string type, string filename) {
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
			return path;
		}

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
				string path = BuildFileDownloadPath(type, filename);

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
