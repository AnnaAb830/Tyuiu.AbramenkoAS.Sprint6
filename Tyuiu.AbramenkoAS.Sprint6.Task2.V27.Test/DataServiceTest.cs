using Tyuiu.AbramenkoAS.Sprint6.Task2.V27.Lib;

namespace Tyuiu.AbramenkoAS.Sprint6.Task2.V27.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMass()
        {
            DataService ds = new DataService();

            double[] res = ds.GetMassFunction(-5, 5);

            Assert.AreEqual(11, res.Length);

            Assert.AreEqual(-27.22, res[0], 0.01);

            Assert.AreEqual(-3.00, res[5], 0.01);
        }
    }
}
