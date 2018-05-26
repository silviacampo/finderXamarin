using System;
using System.Threading.Tasks;
using testXamarin.Services;
using testXamarin.UWP;
using Windows.Storage;
using Xamarin.Forms;

[assembly: Dependency(typeof(SaveAndLoad))]

namespace testXamarin.UWP
{
	// https://msdn.microsoft.com/library/windows/apps/xaml/hh758325.aspx
	public class SaveAndLoad : ISaveAndLoad
	{
		public async Task SaveTextAsync(string filename, string text)
		{
			StorageFolder localFolder = ApplicationData.Current.LocalFolder;
			StorageFile sampleFile = await localFolder.CreateFileAsync(filename, CreationCollisionOption.ReplaceExisting);
			await FileIO.WriteTextAsync(sampleFile, text);
		}
		public async Task<string> LoadTextAsync(string filename)
		{
			StorageFolder storageFolder = ApplicationData.Current.LocalFolder;
			StorageFile sampleFile = await storageFolder.GetFileAsync(filename);
			string text = await Windows.Storage.FileIO.ReadTextAsync(sampleFile);
			return text;
		}
 }
}
