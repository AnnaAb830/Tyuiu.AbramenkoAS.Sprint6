using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.AbramenkoAS.Sprint6.Task2.V27.Lib
{
    public class DataService : ISprint6Task2V27
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = Math.Cos(x) - 2 * x;
                double result;

                if (denominator == 0)
                {
                    result = 0;
                }
                else
                {

                    result = ((2 * x - 3) / (Math.Cos(x) - 2 * x)) + (5 * x) - Math.Sin(x);
                }

                valueArray[count] = Math.Round(result, 2); 
                count++;
            }
            return valueArray;
        }
    }
}
