using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using testXamarin.Services;
using Xamarin.Forms;
using Xamarin.Forms.Platform.WPF;

namespace WPFWindowsService
{
	class Class1 : FormsApplicationPage
    {
		public Class1()
		{
            Forms.Init();
            BackGroundSync.Start();
	}
	}
}
