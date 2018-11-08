using System;
using Foundation;
using UIKit;
using UserNotifications;
using UserNotificationsUI;


namespace TestXamarinNotificationContentExtension
{
	public partial class NotificationViewController : UIViewController, IUNNotificationContentExtension
	{
		protected NotificationViewController(IntPtr handle) : base(handle)
		{
			// Note: this .ctor should not contain any initialization logic.
		}

		public override void ViewDidLoad()
		{
			base.ViewDidLoad();

			// Do any required interface initialization here.
		}

		public void DidReceiveNotification(UNNotification notification)
		{

			// Grab content
			var content = notification.Request.Content;

			// Display content in the UILabels
			//EventTitle.Text = content.Title;
			//EventDate.Text = content.Subtitle;
			//EventMessage.Text = content.Body;

			// Get location and display
			//var location = Content.UserInfo["location"] as string;
			//if (location != null)
			//{
			//	Event.Location.Text = location;
			//}
		}

		[Export("didReceiveNotificationResponse:completionHandler:")]
		public void DidReceiveNotification(UNNotificationResponse response, Action<UNNotificationContentExtensionResponseOption> completionHandler)
		{

			// Update UI when the user interacts with the
			// Notification
			//Server.PostEventResponse += (response) {
				// Take action based on the response
				switch (response.ActionIdentifier)
				{
					case "accept":
						//EventResponse.Text = "Going!";
						//EventResponse.TextColor = UIColor.Green;
						break;
					case "decline":
						//EventResponse.Text = "Not Going.";
						//EventResponse.TextColor = UIColor.Red;
						break;
				}

				// Close Notification
				completionHandler(UNNotificationContentExtensionResponseOption.Dismiss);
			//};
		}
	}
}
