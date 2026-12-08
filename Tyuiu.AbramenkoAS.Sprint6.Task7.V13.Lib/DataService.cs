using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.AbramenkoAS.Sprint6.Task7.V13.Lib
{
    public class DataService : ISprint6Task7V13
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);

            int rows = lines.Length;
            string[] firstLineElements = lines[0].Split(';');
            int columns = firstLineElements.Length;

            int[,] matrix = new int[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                string[] elements = lines[i].Split(';');
                for (int j = 0; j < columns; j++)
                {
                    matrix[i, j] = Convert.ToInt32(elements[j]);
                }
            }

            int targetColumn = 5;

            for (int i = 0; i < rows; i++)
            {
                int val = matrix[i, targetColumn];

                if (val > 0 && val % 2 == 0)
                {
                    matrix[i, targetColumn] = 111; 
                }
            }

            return matrix;
        }
    }
}
