using testXamarin.Models;

namespace testXamarin.Services
{
	public interface IUSBService : IBaseComService
	{
        void LoadItems(IDataStore<Base> baseDataStore, IDataStore<Collar> collarDataStore);
        void Start();
		void Stop();
	}
}
