using Xamarin.Forms;
using Xamarin.Forms.Platform.WPF;

namespace testXamarin.WPF
{
    public partial class MainWindow : FormsApplicationPage
    {
        public MainWindow()
        {
            InitializeComponent();
            Forms.Init();
            LoadApplication(new testXamarin.App());
        }
    }
}
