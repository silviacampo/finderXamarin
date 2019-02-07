using System;
using System.Collections.Generic;
using System.Text;

namespace testXamarin
{
    public class Averager
    {
        private readonly double AverageFactor;
        private double PreviousAverage;
        private readonly object Lock;
        private volatile bool IsFirstCall = true;
        private readonly bool IsAngle;
        private readonly double HighLimit = 270;
        private readonly double LowLimit = 90;

        /// <summary>
        /// Initializes Averager
        /// The averaged value will reach 66% in "AverageFactor" times the DoAverage is called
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
            Lock = new object();
        }

        public double DoAverage(double value)
        {
            double localValue = value;
            lock (Lock)
            {
                if (IsFirstCall)    //Initialize accumulator
                {
                    PreviousAverage = value;
                    IsFirstCall = false;
                    return value;
                }
                if (IsAngle)        //Do the wrap around
                {
                    if ((PreviousAverage - value) > 180)
                    {
                        localValue = value + 360;
                    }
                    else if ((value - PreviousAverage) > 180)
                    {
                        localValue = value - 360;
                    }
                }

                PreviousAverage = Average(PreviousAverage, AverageFactor, localValue);
                if (IsAngle)
                {
                    PreviousAverage = PreviousAverage % 360;
                    PreviousAverage += 360;
                    PreviousAverage = PreviousAverage % 360;
                }
                return PreviousAverage;
            }
        }

        private double Average(double previousValue, double factor, double value2)
        {
            previousValue = ((previousValue * (factor - 1)) + value2) / factor;
            return previousValue;
        }
    }
}
