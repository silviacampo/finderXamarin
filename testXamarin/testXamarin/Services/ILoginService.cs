using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using testXamarin.Models;

namespace testXamarin.Services
{
    public interface ILoginService
    {
		bool IsValidated();
		bool Validate(string username, string password);
		bool ReValidate(string username, string password, bool away, bool totalSilence, Language language);
	}
}
