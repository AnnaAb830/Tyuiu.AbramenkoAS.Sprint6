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
                "1;2;0;4",
                "5;6;0;8",
                "9;1;0;2"
            });

            int[,] res = ds.GetMatrix(path);

            Assert.AreEqual(1, res[0, 2]);
            Assert.AreEqual(1, res[1, 2]);
            Assert.AreEqual(1, res[2, 2]);
            Assert.AreEqual(1, res[0, 0]);
            Assert.AreEqual(4, res[0, 3]);

            File.Delete(path);
        }
    }
}
