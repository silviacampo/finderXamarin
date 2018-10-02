using System.ComponentModel;

namespace testXamarin.Models
{
	public class Base: INotifyPropertyChanged
	{
		public byte BaseNumber { get; set; }
		public string HWId { get; set; }


		public bool IsConnected { get; set; }
		public bool IsPlugged { get; set; }

		public bool IsNotPlugged { get { return !IsPlugged; } }

		public bool IsCharging { get; set; }
		public int Battery { get; set; }

		public bool HasBattery { get; set; }

		public bool IsMissingBattery { get { return !HasBattery; } }

		public int Radio { get; set; }

		public string RadioPercentage { get {
				return Radio.ToString() + "%";
			} }

		public event PropertyChangedEventHandler PropertyChanged = delegate { };

		private string name;
		public string Name
		{
			get { return name; }
			set
			{
				name = value;
				PropertyChanged(this, new PropertyChangedEventArgs("Name"));
			}
		}
	}
}