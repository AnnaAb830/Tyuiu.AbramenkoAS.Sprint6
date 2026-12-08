using Tyuiu.AbramenkoAS.Sprint6.Task6.V2.Lib;

namespace Tyuiu.AbramenkoAS.Sprint6.Task6.V2.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            DataService ds = new DataService();

            string path = @"C:\DataSprint6\InPutDataFileTask6V2.txt";

            Assert.IsTrue(File.Exists(path), "Тестовый файл не найден!");

            string res = ds.CollectTextFromFile(path);

            string wait = "da ijiH M upBSzre YGVyY";

            Assert.AreEqual(wait, res);
        }
    }
}
