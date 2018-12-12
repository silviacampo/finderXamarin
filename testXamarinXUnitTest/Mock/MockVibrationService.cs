using testXamarin.Services;

namespace testXamarinXUnitTest
{
	internal class MockVibrationService : IVibrationService
	{
		public void Cancel()
		{
			throw new System.NotImplementedException();
		}

		public void Vibrate()
		{
			throw new System.NotImplementedException();
		}

		public void VibrateLong()
		{
			throw new System.NotImplementedException();
		}
	}
}