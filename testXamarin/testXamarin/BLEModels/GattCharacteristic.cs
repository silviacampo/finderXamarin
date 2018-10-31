using System;
using System.Collections.Generic;
using System.Reactive.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Plugin.BluetoothLE;

namespace testXamarin.BLEModels
{
    public class GattCharacteristic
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

		public void DoRead()
		{
				try
				{
					Characteristic.Read().Subscribe(
					x => SaveReadValue(x, true)
				);
				}
				catch (Exception ex) {
					var test = ex.Message;
				}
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
		static SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);
		public async Task DoWrite(byte[] bytes)
		{
			await _semaphore.WaitAsync();
			this.Characteristic.Write(bytes).Timeout(TimeSpan.FromSeconds(2)).Subscribe(observer => {
					//_semaphore.Release();
				});
		}

        public void ReleaseSemaphore() {
            _semaphore.Release();
        }
		IDisposable watcher;

		bool notifying;
		public bool IsNotifying
		{
			get => this.notifying;
			private set => this.notifying = value;
		}
		public IDisposable registerandnotifySubscribe { get; set; }

		public async void ToggleNotify()
		{
			if (this.Characteristic.IsNotifying)
			{
				this.watcher?.Dispose();
				this.IsNotifying = false;
			}
			else
			{
				this.IsNotifying = true;
				this.watcher = this.Characteristic
					.RegisterAndNotify()
					.Subscribe(
						x => SaveReadValue(x, true)
					);
			}
		}
	}
}
