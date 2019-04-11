using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace testXamarin.Models
{
    public class User : INotifyPropertyChanged
	{
		public event PropertyChangedEventHandler PropertyChanged = delegate { };
		private string username;
		public string Username
		{
			get { return username; }
			set
			{
				username = value;
				PropertyChanged(this, new PropertyChangedEventArgs("Username"));
			}
		}

		private string password;
		public string Password
		{
			get { return password; }
			set
			{
				password = value;
				PropertyChanged(this, new PropertyChangedEventArgs("Password"));
			}
		}

		private bool away;
		public bool Away
		{
			get { return away; }
			set
			{
				away = value;
				PropertyChanged(this, new PropertyChangedEventArgs("Away"));
			}
		}

		private bool totalSilence;
		public bool TotalSilence
		{
			get { return totalSilence; }
			set
			{
				totalSilence = value;
				PropertyChanged(this, new PropertyChangedEventArgs("TotalSilence"));
			}
		}

		private bool missingSubscription;
		public bool MissingSubscription
		{
			get { return missingSubscription; }
			set
			{
				missingSubscription = value;
				PropertyChanged(this, new PropertyChangedEventArgs("MissingSubscription"));
			}
		}

		private Language language;
		public Language Language
		{
			get { return language; }
			set
			{
				language = value;
				PropertyChanged(this, new PropertyChangedEventArgs("Language"));
			}
		}
	}
}
