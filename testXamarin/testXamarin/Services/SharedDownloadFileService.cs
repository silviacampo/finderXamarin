using System;
using System.IO;
using System.Text;
using Xamarin.Forms;

namespace testXamarin.Services
{
	class SharedDownloadFileService : IDownloadFileService
	{
		private string BuildFileName(string filename, string extension, byte versionMajor, byte versionMinor, byte versionBuild, byte versionRevision)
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

		public string BuildFileName(BLEModels.Packet.FileDescriptorType FileType, byte VersionMayor, byte VersionMinor, byte VersionBuild, byte VersionRevision) {
			string fullfilename = string.Empty;
			switch (FileType)
			{
				case BLEModels.Packet.FileDescriptorType.GpsEphemeris:
					fullfilename = BuildFileName(GlobalService.GPSFilename, GlobalService.GPSExtension, VersionMayor, VersionMinor, VersionBuild, VersionRevision);
					break;
				case BLEModels.Packet.FileDescriptorType.BaseBleUpdate:
					fullfilename = BuildFileName(GlobalService.BaseBLEUpdateFilename, GlobalService.BaseBLEUpdateExtension, VersionMayor, VersionMinor, VersionBuild, VersionRevision);
					break;
				case BLEModels.Packet.FileDescriptorType.BaseLoraUpdate:
					fullfilename = BuildFileName(GlobalService.BaseLoraUpdateFilename, GlobalService.BaseLoraUpdateExtension, VersionMayor, VersionMinor, VersionBuild, VersionRevision);
					break;
				case BLEModels.Packet.FileDescriptorType.BaseConfig:
					fullfilename = BuildFileName(GlobalService.BaseConfigFilename, GlobalService.BaseConfigExtension, VersionMayor, VersionMinor, VersionBuild, VersionRevision);
					break;
				case BLEModels.Packet.FileDescriptorType.CollarConfig:
					fullfilename = BuildFileName(GlobalService.CollarConfigFilename, GlobalService.CollarConfigExtension, VersionMayor, VersionMinor, VersionBuild, VersionRevision);
					break;
				case BLEModels.Packet.FileDescriptorType.CollarLoraUpdate:
					fullfilename = BuildFileName(GlobalService.CollarLoraUpdateFilename, GlobalService.CollarLoraUpdateExtension, VersionMayor, VersionMinor, VersionBuild, VersionRevision);
					break;
				case BLEModels.Packet.FileDescriptorType.GpsUpdate:
					fullfilename = BuildFileName(GlobalService.CollarGPSUpdateFilename, GlobalService.CollarGPSUpdateExtension, VersionMayor, VersionMinor, VersionBuild, VersionRevision);
					break;
				default:
					break;
			}
			return fullfilename;
		}

		public string BuildFilePath(string type, string filename) {
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), type, filename);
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
				string path = BuildFilePath(type, filename);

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
