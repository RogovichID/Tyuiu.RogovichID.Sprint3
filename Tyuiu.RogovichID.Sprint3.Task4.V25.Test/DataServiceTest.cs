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

            int startValue = -5;
            int stopValue = 5;

            double res = ds.Calculate(startValue, stopValue);

            Assert.AreEqual(8.995, res, 0.0001);
        }
    }
}