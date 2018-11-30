//https://www.devprotocol.com/change-the-font-type-of-a-navigationpage-title-in-xamarin-forms/
using System;
using Android.Content;
using Android.Graphics;
using testXamarin.Droid.Renderers;
using Xamarin.Forms;
using Xamarin.Forms.Platform.Android.AppCompat;

[assembly: ExportRenderer(typeof(NavigationPage), typeof(FontAwesomeNavigationPageRenderer))]
namespace testXamarin.Droid.Renderers
{
	public class FontAwesomeNavigationPageRenderer : NavigationPageRenderer
	{
		Context _context;

		public FontAwesomeNavigationPageRenderer(Context context) : base(context)
		{
			_context = context;
		}

		private Android.Support.V7.Widget.Toolbar toolbar;

		public override void OnViewAdded(Android.Views.View child)
		{
			base.OnViewAdded(child);
			if (child.GetType() == typeof(Android.Support.V7.Widget.Toolbar))
			{
				toolbar = (Android.Support.V7.Widget.Toolbar)child;
				toolbar.ChildViewAdded += Toolbar_ChildViewAdded;
			}
		}

		void Toolbar_ChildViewAdded(object sender, ChildViewAddedEventArgs e)
		{
			var view = e.Child.GetType();

			if (e.Child.GetType() == typeof(Android.Widget.TextView))
			{
				var textView = (Android.Widget.TextView)e.Child;
				var spaceFont = Typeface.CreateFromAsset(_context.ApplicationContext.Assets, "Font Awesome 5 Free-Solid-900.otf");
				textView.Typeface = spaceFont;
				toolbar.ChildViewAdded -= Toolbar_ChildViewAdded;
			}
			// If your app is not using the AppCompatTextView, you don't need this check
			if (e.Child.GetType() == typeof(Android.Support.V7.Widget.AppCompatTextView))
			{
				var textView = (Android.Support.V7.Widget.AppCompatTextView)e.Child;
				//var spaceFont = Typeface.CreateFromAsset(_context.ApplicationContext.Assets, "Font Awesome 5 Free-Solid-900.otf");
				//textView.Typeface = spaceFont;
				toolbar.ChildViewAdded -= Toolbar_ChildViewAdded;
			}
		}
	}
}