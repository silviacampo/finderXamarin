using System.Threading.Tasks;
using testXamarin.Services;

namespace testXamarinXUnitTest
{
	public class MockLoginService: ILoginService
	{
		public MockLoginService()
		{ 
		}

		public bool IsValidated()
		{
			return true;
		}

        public bool Validate(string username, string password)
		{
			return username == "John" && password == "123456";
		}

		public bool ReValidate(string username, string password, bool away, bool totalSilence)
		{
			return username == "John" && password == "123456";
		}

		Task<bool> ILoginService.ReValidate(string username, string password, bool away, bool totalSilence)
		{
			throw new System.NotImplementedException();
		}
	}
}