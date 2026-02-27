using System.ComponentModel;
using Newtonsoft.Json;

namespace testXamarin.Models
{
	public class Base: INotifyPropertyChanged
	{
		public event PropertyChangedEventHandler PropertyChanged = delegate { };
		[JsonProperty(PropertyName = "bn")]
		public byte BaseNumber { get; set; }
		[JsonProperty(PropertyName = "hw")]
		public string HWId { get; set; }


		private string name;
		[JsonProperty(PropertyName = "n")]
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
		[JsonProperty(PropertyName = "co")]
		[JsonConverter(typeof(BoolConverter))]
		public bool IsConnected {
			get { return isConnected; }
			set {
				isConnected = value;
				PropertyChanged(this, new PropertyChangedEventArgs("IsConnected"));
			}
		}

		private string connectedTo;
		[JsonProperty("cot")]
		public string ConnectedTo
		{
			get { return connectedTo; }
			set
			{
				connectedTo = value;
				PropertyChanged(this, new PropertyChangedEventArgs("ConnectedTo"));
				PropertyChanged(this, new PropertyChangedEventArgs("ConnectedToLabel"));
			}
		}
		public string ConnectedToLabel
		{
			get
			{
				if (connectedTo != null && connectedTo.Length > 0)
					return "to " + ConnectedTo;
				else
					return string.Empty;
			}
		}

		private bool isPlugged;
		[JsonProperty(PropertyName = "pl")]
		[JsonConverter(typeof(BoolConverter))]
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
		[JsonProperty(PropertyName = "ch")]
		[JsonConverter(typeof(BoolConverter))]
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
		[JsonProperty(PropertyName = "bt")]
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
		[JsonProperty(PropertyName = "hbt")]
		[JsonConverter(typeof(BoolConverter))]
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
		[JsonProperty(PropertyName = "r")]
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