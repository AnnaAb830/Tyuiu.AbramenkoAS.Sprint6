using Tyuiu.AbramenkoAS.Sprint6.Task5.V4.Lib;

namespace Tyuiu.AbramenkoAS.Sprint6.Task5.V4.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string path = @"C:\DataSprint6\InPutDataFileTask5V4.txt";

            Assert.IsTrue(File.Exists(path), "Файл не найден! Проверьте путь.");

            double[] res = ds.LoadFromDataFile(path);

            Assert.IsNotNull(res);
            Assert.IsTrue(res.Length > 0);

            foreach (double item in res)
            {
                Assert.AreEqual(0, item % 1, "В массиве остались дробные числа!");
            }
        }
    }
}
