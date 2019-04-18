using testXamarin.Models;
using testXamarin.Services;

namespace testXamarinXUnitTest
{
	internal class MockSharedLoginDataStore : ILoginDataStore
	{
		public User User { get; set; }

		public MockSharedLoginDataStore(string u, string p)
		{
			User = new User { Username = u, Password = p, Away = false, MissingSubscription = false, TotalSilence = false, Language = new Language() { Name = "en", DisplayName = "English" } };			
		}

		public User GetCredentials()
		{
			return User;
		}

		public void RemoveCredentials()
		{
			User = null;
		}

		public void StoreCreadentials(string username, string password, bool away = false, bool totalSilence = false, Language language = null)
		{
			User = new User { Username = username, Password = password, Away = away, MissingSubscription = false, TotalSilence = totalSilence, Language = language };
		}

		public void StoreMissingSubscription(bool missing)
		{
			User.MissingSubscription = missing;
		}
	}
}