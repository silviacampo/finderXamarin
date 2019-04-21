using System.ComponentModel;
using Newtonsoft.Json;

namespace testXamarin.Models
{
		public class Collar: INotifyPropertyChanged
	{
		public event PropertyChangedEventHandler PropertyChanged = delegate { };

		[JsonProperty(PropertyName = "cn")]
		public byte CollarNumber { get; set; }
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
		[JsonProperty(PropertyName = "bn")]
		public byte BaseNumber { get; set; }

		private bool isConnected;
		[JsonProperty(PropertyName = "co")]
		[JsonConverter(typeof(BoolConverter))]
		public bool IsConnected
		{
			get { return isConnected; }
			set
			{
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
					return AppResources.ToLabel + " " + ConnectedTo;
				else
					return string.Empty;
			}
		}

		private bool isGPSConnected;
		[JsonProperty(PropertyName = "gps")]
		[JsonConverter(typeof(BoolConverter))]
		public bool IsGPSConnected
		{
			get { return isGPSConnected; }
			set
			{
				isGPSConnected = value;
				PropertyChanged(this, new PropertyChangedEventArgs("IsGPSConnected"));
				PropertyChanged(this, new PropertyChangedEventArgs("IsNotGPSConnected"));
			}
		}
		public bool IsNotGPSConnected { get { return !IsGPSConnected; } }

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
		public string RadioPercentage
		{
			get
			{
				return Radio.ToString() + "%";
			}
		}

		private bool isLost;
		[JsonProperty(PropertyName = "l")]
		[JsonConverter(typeof(BoolConverter))]
		public bool IsLost
		{
			get { return isLost; }
			set
			{
				isLost = value;
				PropertyChanged(this, new PropertyChangedEventArgs("IsLost"));
			}
		}
	}
	}

