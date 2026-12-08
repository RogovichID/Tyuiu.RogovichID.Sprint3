using Tyuiu.RogovichID.Sprint3.Task3.V12.Lib;
namespace Tyuiu.RogovichID.Sprint3.Task3.V12.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMaxCharCount()
        {
            DataService ds = new DataService();

            string value = "bkkrrk ckkkcs ksr";
            char item = 'k';

            int res = ds.GetMaxCharCount(value, item);

            Assert.AreEqual(3, res);
        }
    }
}