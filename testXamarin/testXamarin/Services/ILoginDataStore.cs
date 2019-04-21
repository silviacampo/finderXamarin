using testXamarin.Models;

namespace testXamarin.Services
{
	public interface ILoginDataStore
    {
		void StoreCreadentials(string username, string password, bool away = false, bool totalSilence = false, Language language = null);
		User GetCredentials();
		void RemoveCredentials();
		void StoreMissingSubscription(bool missing);
	}
}
