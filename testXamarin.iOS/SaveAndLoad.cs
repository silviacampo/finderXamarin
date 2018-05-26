using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using testXamarin.iOS;
using testXamarin.Services;
using Xamarin.Forms;

[assembly: Dependency(typeof(SaveAndLoad))]
namespace testXamarin.iOS
{
		public class SaveAndLoad : ISaveAndLoad
		{
		public Task SaveTextAsync(string filename, string text)
		{
			var documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
			var filePath = Path.Combine(documentsPath, filename);
			return Task.Run(() =>
			{
				System.IO.File.WriteAllText(filePath, text);
			});
		}
			public Task<string> LoadTextAsync(string filename)
			{
				var documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
				var filePath = Path.Combine(documentsPath, filename);				
			return Task.Run(() =>
			{
				return System.IO.File.ReadAllText(filePath);
			});
		}
		}
}
