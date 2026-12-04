using Tyuiu.AbramenkoAS.Sprint6.Task1.V2.Lib;

namespace Tyuiu.AbramenkoAS.Sprint6.Task1.V2.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGet()
        {
            DataService ds = new DataService();

            double[] res = ds.GetMassFunction(-5, 5);

            Assert.AreEqual(11, res.Length);

            Assert.AreEqual(-15.6, res[0], 0.01);

            Assert.AreEqual(3.25, res[5], 0.01);
        }
    }
}
