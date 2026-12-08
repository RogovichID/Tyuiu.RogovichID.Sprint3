using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.RogovichID.Sprint3.Task4.V25.Lib
{
    public class DataService : ISprint3Task4V25
    {
        public double Calculate(int startValue, int stopValue)
        {
            double sum = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                if (x == 0)
                {
                    break;
                }

                double y = Math.Cos(x) - Math.Sin(x);

                if (Math.Abs(y) < 0.0000001)
                {
                    continue;
                }

                sum += x / y;
            }

            return Math.Round(sum,3);
        }
    }
}