using System;
using System.Collections.Generic;
using System.Text;

namespace testXamarin
{
    class Averager
    {
		private double AverageFactor;
		private double PreviousAverage;
		private bool IsFirstCall = true;
		private bool IsAngle;
		private double HighLimit = 270;
		private double LowLimit = 90;

		/// <summary>
		/// Initializes Averager
		/// The averaged value will reach 66% in "AverageFactor" times 	the DoAverage is called
		/// and 99% in 5 times the "Average factor"
		/// Noise will be reduced "Average Factor" times
		/// IsAngle = true suposses degrees from 0 to 360
		/// </summary>
		/// <param name="averageFactor"></param>
		/// <param name="isAngle"></param>
		public Averager(double averageFactor, bool isAngle)
		{
			if (averageFactor < 1)
			{
				throw new Exception("averageFactor should be >= to 1");
			}
			AverageFactor = averageFactor;
			IsAngle = isAngle;
		}

		public double DoAverage(double value)
		{
			if (IsFirstCall)    //Initialize accumulator
			{
				PreviousAverage = value;
				IsFirstCall = false;
				return value;
			}
			double localValue = value;
			if (IsAngle)        //Do the wrap around
			{
				if ((PreviousAverage > HighLimit) && (value < LowLimit))
				{
					localValue = value + 360;
				}
				else if ((value > HighLimit) && (PreviousAverage <
LowLimit))
				{
					localValue = value - 360;
				}
			}

			localValue = ((PreviousAverage * (AverageFactor - 1) +
localValue) / AverageFactor);

			if (IsAngle)
			{
				PreviousAverage = localValue % 360;
			}
			return PreviousAverage;
		}
	}
}
