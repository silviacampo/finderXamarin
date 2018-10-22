namespace testXamarin.Droid
{
	public static class Constants
	{
		public const int DELAY_BETWEEN_LOG_MESSAGES = 5000; // milliseconds
		public const int SERVICE_RUNNING_NOTIFICATION_ID = 10000;
		public const string SERVICE_STARTED_KEY = "has_service_been_started";
		public const string BROADCAST_MESSAGE_KEY = "broadcast_message";
		public const string NOTIFICATION_BROADCAST_ACTION = "testXamarin.Notification.Action";

		public const string ACTION_START_SERVICE = "testXamarin.action.START_SERVICE";
		public const string ACTION_STOP_SERVICE = "testXamarin.action.STOP_SERVICE";
		public const string ACTION_RESTART_TIMER = "testXamarin.action.RESTART_TIMER";
		public const string ACTION_MAIN_ACTIVITY = "testXamarin.action.MAIN_ACTIVITY";
	}
}