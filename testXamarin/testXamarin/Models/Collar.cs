using System.ComponentModel;

namespace testXamarin.Models
{
		public class Collar: INotifyPropertyChanged
	{
		public event PropertyChangedEventHandler PropertyChanged = delegate { };

		public byte CollarNumber { get; set; }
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

		public byte BaseNumber { get; set; }

		private bool isConnected;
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
		public string ConnectedTo
		{
			get { return connectedTo; }
			set
			{
				connectedTo = value;
				PropertyChanged(this, new PropertyChangedEventArgs("ConnectedTo"));
			}
		}

		private bool isGPSConnected;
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
		}
	}

