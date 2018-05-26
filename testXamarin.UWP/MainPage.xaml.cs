using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

namespace testXamarin.UWP
{
    public sealed partial class MainPage
    {
        public MainPage()
        {
            this.InitializeComponent();

            LoadApplication(new testXamarin.App());
        }

		internal async void DisplayFiles(Windows.Storage.StorageFolder folder)
		{
			foreach (Windows.Storage.StorageFile f in await ReadFiles(folder, ".ms"))
			{
				FilesBlock.Text += "  " + f.Name + "\n";
			}
		}

		internal async System.Threading.Tasks.Task<IReadOnlyList<Windows.Storage.StorageFile>>
			ReadFiles(Windows.Storage.StorageFolder folder, string fileExtension)
		{
			var options = new Windows.Storage.Search.QueryOptions();
			options.FileTypeFilter.Add(fileExtension);
			var query = folder.CreateFileQueryWithOptions(options);
			var files = await query.GetFilesAsync();

			return files;
		}
	}
}
