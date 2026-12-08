using Tyuiu.RogovichID.Sprint3.Task5.V22.Lib;

namespace Tyuiu.RogovichID.Sprint3.Task5.V22
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #3 | Выполнил: Рогович И.Д. | ИБКС6-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Добавление к решению итоговых проектов по спринту                 *");
            Console.WriteLine("* Задание #5                                                              *");
            Console.WriteLine("* Вариант #22                                                             *");
            Console.WriteLine("* Выполнил: Рогович И.Д. | ИБКС6-26-1                                    *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Используя вложенные циклы вычислить сумму ряда по формуле:             *");
            Console.WriteLine("* y = Sum(i=1..3) Sum(k=1..12) (x^3 * sin(k) + 2), x = 2                 *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                       *");
            Console.WriteLine("***************************************************************************");

            int x = 2;
            int startValue1 = 1;
            int startValue2 = 1;
            int stopValue1 = 3;
            int stopValue2 = 12;

            Console.WriteLine("Значение x: " + x);
            Console.WriteLine("Начальное значение i: " + startValue1);
            Console.WriteLine("Начальное значение k: " + startValue2);
            Console.WriteLine("Конечное значение i: " + stopValue1);
            Console.WriteLine("Конечное значение k: " + stopValue2);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            double res = ds.GetSumSumSeries(x, startValue1, startValue2, stopValue1, stopValue2);

            Console.WriteLine("Сумма ряда = " + res.ToString("F3"));

            Console.ReadKey();
        }
    }
}