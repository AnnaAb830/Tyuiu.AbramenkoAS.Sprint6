using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.AbramenkoAS.Sprint6.Task1.V2.Lib
{
    public class DataService : ISprint6Task1V2
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {

                if ((Math.Sin(x) + 2) == 0)
                {
                    valueArray[count] = 0;
                }
                else
                {
                    valueArray[count] = Math.Round((5 * x + 2.5) / (Math.Sin(x) + 2) + 2 * x + 2, 2);
                }
                count++;
            }
            return valueArray;
        }
    }
}
