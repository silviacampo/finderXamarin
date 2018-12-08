using System;
using System.IO;
using Xamarin.Forms;

namespace testXamarin.Shared.Services
{
	class DownloadFileService
	{
		public static string GetLocalPath(string type, string filename)
		{
			string path = "";
#if __ANDROID__
			path = Path.Combine(Xamarin.Essentials.FileSystem.AppDataDirectory, Android.OS.Environment.DirectoryDownloads, type, filename);
#else
#if __IOS__
		path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), type, filename);
#else
#if __MAC__
path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), type, filename);
#else
#if WINDOWS_UWP
path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), type, filename);
#else
 if (Device.RuntimePlatform == "WPF")
			{
				path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), type, filename);
			}
#endif
#endif
#endif
#endif
			return path;
		}
	}
}
