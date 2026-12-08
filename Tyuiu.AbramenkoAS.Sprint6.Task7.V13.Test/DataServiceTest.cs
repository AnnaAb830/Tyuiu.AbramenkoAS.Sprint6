using Tyuiu.AbramenkoAS.Sprint6.Task7.V13.Lib;

namespace Tyuiu.AbramenkoAS.Sprint6.Task7.V13.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            DataService ds = new DataService();
            string path = "test_matrix.csv";

            File.WriteAllLines(path, new string[] {
                "1;2;3;4;5;4",
                "1;2;3;4;5;-3"
            });

            int[,] res = ds.GetMatrix(path);

            Assert.AreEqual(111, res[0, 5]);
            Assert.AreEqual(-3, res[1, 5]);
            Assert.AreEqual(1, res[0, 0]);

            File.Delete(path);
        }
    }
}
