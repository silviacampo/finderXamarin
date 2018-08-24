using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using testXamarin.Services;
using testXamarin.UWP;

[assembly: Xamarin.Forms.Dependency(typeof(UWPDeviceInfoStore))]
namespace testXamarin.UWP
{	
	class UWPDeviceInfoStore : IDeviceInfoStore
	{
		public string GetIdentifier()
		{
			//Enable ID_CAP_IDENTITY_DEVICE in capabilities. ==> not found

			// byte[] myDeviceId = (byte[])Microsoft.Phone.Info.DeviceExtendedProperties.GetValue("DeviceUniqueId");
			//return Convert.ToBase64String(myDeviceId);
			return string.Empty;
		}
	}
}
