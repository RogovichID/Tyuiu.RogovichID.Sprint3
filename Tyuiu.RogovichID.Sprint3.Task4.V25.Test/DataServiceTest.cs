using Tyuiu.RogovichID.Sprint3.Task4.V25.Lib;

namespace Tyuiu.RogovichID.Sprint3.Task4.V25.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            double a = 1;

            double res = ds.Calculate(a);

            Assert.AreEqual(8.995, res);
        }
    }
}