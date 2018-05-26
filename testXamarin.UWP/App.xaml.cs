using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using PCLStorage;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;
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
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    sealed partial class App : Application
    {
        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            this.InitializeComponent();
            this.Suspending += OnSuspending;
        }

		public async Task PCLStorageSample()
		{
			//C:\Users\scampo\AppData\Local\Packages\ec0cc741-fd3e-485c-81be-68815c480690_hma5z8g0e8z20\LocalState\csharp\username.txt

			String folderName ="csharp" ;
			IFolder folder = FileSystem.Current.LocalStorage;
			folder = await folder.CreateFolderAsync(folderName, CreationCollisionOption.ReplaceExisting);

			String filename ="username.txt";

			IFile file = await folder.CreateFileAsync(filename, CreationCollisionOption.ReplaceExisting);

			try {
				//Access Denied
				//IFolder rootFolder = await FileSystem.Current.GetFolderFromPathAsync(@"C:\Users\scampo\source\repos\testXamarin\testXamarin\testXamarin.UWP\bin\x86\Debug");

				IFile file2 = await FileSystem.Current.GetFileFromPathAsync(@"C:\Users\scampo\source\repos\testXamarin\testXamarin\testXamarin.UWP\bin\x86\Debug\ram.txt");
				await file2.ReadAllTextAsync();
			}
			catch (Exception ex) {
				string exception = ex.Message;
			}

			//https://github.com/acaliaro/TestReadFile
			//https://docs.microsoft.com/en-us/windows/uwp/files/file-access-permissions
			//https://docs.microsoft.com/en-us/previous-versions/windows/apps/hh464906(v=win.10)#autoplay
			//https://msdn.microsoft.com/en-us/library/Hh452731
			//https://msdn.microsoft.com/en-us/library/hh452728

		}

		//public async Task<bool> IsFolderExistAsync(this string folderName, IFolder rootFolder = null)
		//{
		//	// get hold of the file system  
		//	IFolder folder = rootFolder ?? FileSystem.Current.LocalStorage;
		//	ExistenceCheckResult folderexist = await folder.CheckExistsAsync(folderName);
		//	// already run at least once, don't overwrite what's there  
		//	if (folderexist == ExistenceCheckResult.FolderExists)
		//	{
		//		return true;

		//	}
		//	return false;
		//}

		//public async Task<bool> IsFileExistAsync(this string fileName, IFolder rootFolder = null)
		//{
		//	// get hold of the file system  
		//	IFolder folder = rootFolder ?? FileSystem.Current.LocalStorage;
		//	ExistenceCheckResult folderexist = await folder.CheckExistsAsync(fileName);
		//	// already run at least once, don't overwrite what's there  
		//	if (folderexist == ExistenceCheckResult.FileExists)
		//	{
		//		return true;

		//	}
		//	return false;
		//}

		//public async Task<bool> DeleteFile(this string fileName, IFolder rootFolder = null)
		//{
		//	IFolder folder = rootFolder ?? FileSystem.Current.LocalStorage;
		//	bool exist = await IsFileExistAsync(fileName,folder);
		//	if (exist == true)
		//	{
		//		IFile file = await folder.GetFileAsync(fileName);
		//		await file.DeleteAsync();
		//		return true;
		//	}
		//	return false;
		//}

		////public async Task<bool> WriteTextAllAsync(this string filename, string content = "", IFolder rootFolder = null)
		////{
		////	IFile file = await filename.CreateFile(rootFolder);
		////	await file.WriteAllTextAsync(content);
		////	return true;
		////}

		//public async Task<string> ReadAllTextAsync(this string fileName, IFolder rootFolder = null)
		//{
		//	string content = "";
		//	IFolder folder = rootFolder ?? FileSystem.Current.LocalStorage;
		//	bool exist = await IsFileExistAsync(fileName, folder);
		//	if (exist == true)
		//	{
		//		IFile file = await folder.GetFileAsync(fileName);
		//		content = await file.ReadAllTextAsync();
		//	}
		//	return content;
		//}


protected override void OnFileActivated(FileActivatedEventArgs args)
{
    var rootFrame = Window.Current.Content as Frame;
    var page = rootFrame.Content as MainPage;

    // Call ShowFolders with root folder from device storage.
    page.DisplayFiles(args.Files[0] as Windows.Storage.StorageFolder);

    base.OnFileActivated(args);

			//https://success.trendmicro.com/solution/1095310-enabling-smart-autorun-prevention-in-officescan-osce
		}


		/// <summary>
		/// Invoked when the application is launched normally by the end user.  Other entry points
		/// will be used such as when the application is launched to open a specific file.
		/// </summary>
		/// <param name="e">Details about the launch request and process.</param>
		protected override void OnLaunched(LaunchActivatedEventArgs e)
        {
			PCLStorageSample();

			Frame rootFrame = Window.Current.Content as Frame;

            // Do not repeat app initialization when the Window already has content,
            // just ensure that the window is active
            if (rootFrame == null)
            {
                // Create a Frame to act as the navigation context and navigate to the first page
                rootFrame = new Frame();

                rootFrame.NavigationFailed += OnNavigationFailed;

                Xamarin.Forms.Forms.Init(e);

                if (e.PreviousExecutionState == ApplicationExecutionState.Terminated)
                {
                    //TODO: Load state from previously suspended application
                }

                // Place the frame in the current Window
                Window.Current.Content = rootFrame;
            }

            if (rootFrame.Content == null)
            {
                // When the navigation stack isn't restored navigate to the first page,
                // configuring the new page by passing required information as a navigation
                // parameter
                rootFrame.Navigate(typeof(MainPage), e.Arguments);
            }
            // Ensure the current window is active
            Window.Current.Activate();
        }

        /// <summary>
        /// Invoked when Navigation to a certain page fails
        /// </summary>
        /// <param name="sender">The Frame which failed navigation</param>
        /// <param name="e">Details about the navigation failure</param>
        void OnNavigationFailed(object sender, NavigationFailedEventArgs e)
        {
            throw new Exception("Failed to load Page " + e.SourcePageType.FullName);
        }

        /// <summary>
        /// Invoked when application execution is being suspended.  Application state is saved
        /// without knowing whether the application will be terminated or resumed with the contents
        /// of memory still intact.
        /// </summary>
        /// <param name="sender">The source of the suspend request.</param>
        /// <param name="e">Details about the suspend request.</param>
        private void OnSuspending(object sender, SuspendingEventArgs e)
        {
            var deferral = e.SuspendingOperation.GetDeferral();
            //TODO: Save application state and stop any background activity
            deferral.Complete();
        }
    }
}
