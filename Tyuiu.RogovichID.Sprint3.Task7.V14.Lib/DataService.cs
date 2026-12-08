using tyuiu.cources.programming.interfaces.Sprint3;
namespace Tyuiu.RogovichID.Sprint3.Task7.V14.Lib
{
    public class DataService : ISprint3Task7V14
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] res = new double[len];

            for (int i = 0; i < len; i++)
            {
                int x = startValue + i;

                double denominator = Math.Sin(x) + 1;

                if (Math.Abs(denominator) < 0.0000001)
                {
                    res[i] = 0;
                }
                else
                {
                    res[i] = Math.Round(2 * x - 4 + (2 * x - 1) / denominator, 2);
                }
            }

            return res;
        }
    }
}