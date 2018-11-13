using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace testXamarin.BLEModels
{
    public interface ICharacteristic
    {
		Task DoWrite(byte[] bytes);
		IObservable<ICharacteristicResult> Register(bool indicate);
	}

	public interface ICharacteristicResult
	{
		byte[] ReadData();
	}
}
