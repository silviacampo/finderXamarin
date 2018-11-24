
using testXamarin.Services;

namespace testXamarin.Droid
{
	class AndroidFileSystemService : IFileSystemService
	{
		public string GetDownloadPath()
		{
			string path = "";// ApplicationContext.GetExternalFilesDir(Android.OS.Environment.DirectoryDownloads).AbsolutePath;
			return path;
		}
	}
}