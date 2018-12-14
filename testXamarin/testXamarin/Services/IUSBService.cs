using System.Collections.Generic;
using testXamarin.Models;

namespace testXamarin.Services
{
	public delegate List<string> GetPortName();

	public interface IUSBService : IBaseComService
	{
		void LoadItems(IDataStore<Base> baseDataStore, IDataStore<Collar> collarDataStore, IDownloadFileService downloadFileService);
	}
}
