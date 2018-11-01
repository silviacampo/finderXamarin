using testXamarin.Models;

namespace testXamarin.Services
{
	public interface ISharedLoginDataStore
    {
		void StoreCreadentials(string username, string password, bool away = false);
		User GetCredentials();
		void RemoveCredentials();
	}
}
