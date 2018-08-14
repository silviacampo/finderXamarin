namespace testXamarin.Models
{
	public class Base
    {
        public string Id { get; set; }
		public string Name { get; set; }
		public bool IsConnected { get; set; }
		public bool IsPlugged { get; set; }
		public bool IsCharging { get; set; }
		public int Battery { get; set; }
		public int Radio { get; set; }

		public string RadioPercentage { get {
				return Radio.ToString() + "%";
			} }

		public string Text { get; set; }
        public string Description { get; set; }
    }
}