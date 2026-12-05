using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.AbramenkoAS.Sprint6.Task3.V2.Lib
{
    public class DataService : ISprint6Task3V2
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);
            int[,] res = new int[rows, columns];
            Array.Copy(matrix, res, matrix.Length);

            for (int j = 0; j < columns; j++)
            {
                if (res[0, j] % 2 == 0)
                {
                    res[0, j] = 0; 
                }
            }

            return res;
        }
    }
}
