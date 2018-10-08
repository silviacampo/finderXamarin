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
			throw new System.NotImplementedException();
		}

        public void Logout()
        {
            throw new System.NotImplementedException();
        }

        public bool Validate(string username, string password, bool away)
		{
			return username == "John" && password == "123456";
		}
	}
}