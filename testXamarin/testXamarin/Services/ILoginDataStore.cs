using testXamarin.Models;

namespace testXamarin.Services
{
	public interface ILoginDataStore
    {
		void StoreCreadentials(string username, string password, bool away = false, bool totalSilence = false, string language = "");
		User GetCredentials();
		void RemoveCredentials();
		void StoreMissingSubscription(bool missing);
	}
}
