using Tyuiu.AbramenkoAS.Sprint6.Task0.V18.Lib;

namespace Tyuiu.AbramenkoAS.Sprint6.Task0.V18.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();

            double wait = 1.056;
            double res = ds.Calculate(3);

            Assert.AreEqual(wait, res);
        }
    }
}
