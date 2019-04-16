using testXamarin.Models;
using testXamarin.Services;

namespace testXamarinXUnitTest
{
	internal class MockSharedLoginDataStore : ILoginDataStore
	{
		private string username;
		private string password;

		public MockSharedLoginDataStore(string u, string p)
		{
			this.username = u;
			this.password = p;
		}

		public User GetCredentials()
		{
			return new User { Username = this.username, Password = this.password, Away = false, MissingSubscription = false, TotalSilence = false, Language = new Language() {  Name="en", DisplayName = "English"} };
		}

		public void RemoveCredentials()
		{
			throw new System.NotImplementedException();
		}

		public void StoreCreadentials(string username, string password, bool away = false, bool totalSilence = false, Language language = null)
		{
			
		}

		public void StoreMissingSubscription(bool missing)
		{
			throw new System.NotImplementedException();
		}
	}
}