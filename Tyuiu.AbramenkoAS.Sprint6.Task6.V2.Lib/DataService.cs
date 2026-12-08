using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.AbramenkoAS.Sprint6.Task6.V2.Lib
{
    public class DataService : ISprint6Task6V2
    {
        public string CollectTextFromFile(string path)
        {
            string[] lines = File.ReadAllLines(path);

            List<string> secondWords = new List<string>();

            foreach (string line in lines)
            {
                string[] words = line.Split(new char[] { ' ', '.', ',' }, StringSplitOptions.RemoveEmptyEntries);

                if (words.Length >= 2)
                {
                    secondWords.Add(words[1]);
                }
            }

            return string.Join(" ", secondWords);
        }
    }
}
