using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace testXamarin.Services
{
	public interface ISaveAndLoad
	{
		Task SaveTextAsync(string filename, string text);
		Task<string> LoadTextAsync(string filename);
	}
}
