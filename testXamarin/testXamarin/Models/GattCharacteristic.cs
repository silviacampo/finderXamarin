using System;
using System.Collections.Generic;
using System.Reactive.Linq;
using System.Text;
using System.Threading.Tasks;
using Plugin.BluetoothLE;

namespace testXamarin.Models
{
    class GattCharacteristic
    {
		public IGattCharacteristic Characteristic { get; }

		public GattCharacteristic(IGattCharacteristic characteristic)
		{
			this.Characteristic = characteristic;
		}

		public void DoReadNotify()
		{
			this.Characteristic
				.Read()
				.Timeout(TimeSpan.FromSeconds(2))
				.Subscribe(
					x => SaveReadValue(x, true)
				);
		}

		public async Task DoReadAsync()
		{
			var result = await Characteristic.Read();
			byte[] datainbytes = result.Data;
			string dataStr = Encoding.UTF8.GetString(result.Data, 0, result.Data.Length);
		}

		string myvalue;
		void SaveReadValue(CharacteristicGattResult result, bool fromUtf8)
		{
			if (result.Data == null)
				myvalue = "EMPTY";

			else
				myvalue = fromUtf8
					? Encoding.UTF8.GetString(result.Data, 0, result.Data.Length)
					: BitConverter.ToString(result.Data);
		}
	}
}
