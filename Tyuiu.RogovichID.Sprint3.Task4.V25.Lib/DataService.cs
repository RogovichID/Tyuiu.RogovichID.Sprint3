using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.RogovichID.Sprint3.Task4.V25.Lib
{
    public class DataService : ISprint3Task4V25
    {
        public double Calculate(double a)
        {
            double sum = 0;

            for (double x = -5; x <= 5; x += a)
            {
                if (Math.Abs(x) < 0.0000001)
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