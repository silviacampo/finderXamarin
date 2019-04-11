using testXamarin.Models;

namespace testXamarin.Services
{
	public interface ILoginService
    {
		bool IsValidated(out User u);
		bool Validate(string username, string password);
		bool ReValidate(string username, string password, bool away, bool totalSilence, Language language);
	}
}
