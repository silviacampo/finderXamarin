using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using testXamarin.Services;
using testXamarin.WPF;
using Xamarin.Forms;

[assembly: Dependency(typeof(WPFIOPortService))]
namespace testXamarin.WPF
{
	class WPFIOPortService : IIOPortService
	{
		public GetPortName GetPorts()
		{
			return new GetPortName(GetPortNames);
		}

		private List<string> GetPortNames() {
			return SerialPort.GetPortNames().ToList();
		}
	}
}
