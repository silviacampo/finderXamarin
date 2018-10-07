using System;
using System.Collections.Generic;
using System.Text;

namespace testXamarin.Services
{
    public interface ILoginService
    {
		bool IsValidated();
		bool Validate(string username, string password, bool away);
		void Logout();
	}
}
