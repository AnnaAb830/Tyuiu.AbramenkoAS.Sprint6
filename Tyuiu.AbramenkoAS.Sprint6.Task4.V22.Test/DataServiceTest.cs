using Tyuiu.AbramenkoAS.Sprint6.Task4.V22.Lib;

namespace Tyuiu.AbramenkoAS.Sprint6.Task4.V22.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMass()
        {
            DataService ds = new DataService();

            int start = 0;
            int stop = 1;

            double[] wait = new double[] { 0.5, -0.87 };
            double[] res = ds.GetMassFunction(start, stop);

            CollectionAssert.AreEqual(wait, res);
        }
    }
}
