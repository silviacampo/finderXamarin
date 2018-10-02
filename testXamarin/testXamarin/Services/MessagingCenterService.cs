using System;
using System.Collections.Generic;
using System.Text;

namespace testXamarin.Services
{
   public class MessagingCenterService
    {
		public enum Items
		{
			StoreBases,
			NewBase,
			UpdateBaseCore,
			UpdateBaseStatus,
			StoreCollars,
			NewCollar,
			UpdateCollarCore,
			UpdateCollarStatus,
			UpdateCompass,
			UpdateCollarGPS,
			UpdateLocalGPS,
			RemoveCollar,
			RemoveBase,
		}

		public enum Responses {
			FeatureNotSupported,
			PermissionMissing
		}
	}
}
