using System.ComponentModel;

namespace testXamarin.Models
{
	public class Base: INotifyPropertyChanged
	{
		public event PropertyChangedEventHandler PropertyChanged = delegate { };

		public byte BaseNumber { get; set; }
		public string HWId { get; set; }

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

		private bool isConnected;
		public bool IsConnected {
			get { return isConnected; }
			set {
				isConnected = value;
				PropertyChanged(this, new PropertyChangedEventArgs("IsConnected"));
			}
		}

		private string connectedTo;
		public string ConnectedTo
		{
			get { return connectedTo; }
			set
			{
				connectedTo = value;
				PropertyChanged(this, new PropertyChangedEventArgs("ConnectedTo"));
			}
		}

		private bool isPlugged;
		public bool IsPlugged
		{
			get { return isPlugged; }
			set
			{
				isPlugged = value;
				PropertyChanged(this, new PropertyChangedEventArgs("IsPlugged"));
				PropertyChanged(this, new PropertyChangedEventArgs("IsNotPlugged"));
			}
		}
		public bool IsNotPlugged { get { return !IsPlugged; } }


		private bool isCharging;
		public bool IsCharging
		{
			get { return isCharging; }
			set
			{
				isCharging = value;
				PropertyChanged(this, new PropertyChangedEventArgs("IsCharging"));
			}
		}

		private int battery;
		public int Battery
		{
			get { return battery; }
			set
			{
				battery = value;
				PropertyChanged(this, new PropertyChangedEventArgs("Battery"));
			}
		}

		private bool hasBattery;
		public bool HasBattery
		{
			get { return hasBattery; }
			set
			{
				hasBattery = value;
				PropertyChanged(this, new PropertyChangedEventArgs("HasBattery"));
				PropertyChanged(this, new PropertyChangedEventArgs("IsMissingBattery"));
			}
		}
		public bool IsMissingBattery { get { return !HasBattery; } }

		private int radio;
		public int Radio
		{
			get { return radio; }
			set
			{
				radio = value;
				PropertyChanged(this, new PropertyChangedEventArgs("Radio"));
				PropertyChanged(this, new PropertyChangedEventArgs("RadioPercentage"));
			}
		}
		public string RadioPercentage { get {
				return Radio.ToString() + "%";
			} }
	}
}