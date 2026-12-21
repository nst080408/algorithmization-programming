using System;

namespace Task_2_3
{
    /// <summary>
    /// Задание 2-3, вариант 11.
    /// Даны действительные числа a, b, c. Если a &lt; b &lt; c - удвоить эти числа;
    /// если a &gt; b &gt; c - возвести каждое в квадрат; иначе - заменить
    /// их абсолютными значениями. Обработаны ОДЗ ввода и переполнение double.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Основная программа: считывает a, b, c и в зависимости
        /// от соотношения между числами выполняет одно из трёх действий.
        /// </summary>
        static void Main()
        {
            double a = GetDouble("Введите a: ");
            double b = GetDouble("Введите b: ");
            double c = GetDouble("Введите c: ");

            if (a < b && b < c)
            {
                double a1 = 2 * a;
                double b1 = 2 * b;
                double c1 = 2 * c;

                PrintResults("Условие a < b < c выполняется: числа удвоены", a1, b1, c1);
            }
            else if (a > b && b > c)
            {
                double a1 = a * a;
                double b1 = b * b;
                double c1 = c * c;

                // Проверка переполнения типа double.
                if (double.IsInfinity(a1) || double.IsInfinity(b1) || double.IsInfinity(c1))
                {
                    Console.WriteLine("Предупреждение: при возведении в квадрат произошло переполнение double.");
                }

                PrintResults("Условие a > b > c выполняется: числа возведены в квадрат", a1, b1, c1);
            }
            else
            {
                double a1 = Math.Abs(a);
                double b1 = Math.Abs(b);
                double c1 = Math.Abs(c);

                PrintResults("Ни одно из условий не выполняется: числа заменены модулями", a1, b1, c1);
            }
        }

        /// <summary>
        /// Выводит пояснение о выполненном действии и полученные числа.
        /// </summary>
        /// <param name="action">Пояснение о выполненном действии.</param>
        /// <param name="a1">Первое полученное число.</param>
        /// <param name="b1">Второе полученное число.</param>
        /// <param name="c1">Третье полученное число.</param>
        static void PrintResults(string action, double a1, double b1, double c1)
        {
            Console.WriteLine(action + ".");
            Console.WriteLine("a = " + a1);
            Console.WriteLine("b = " + b1);
            Console.WriteLine("c = " + c1);
        }

        /// <summary>
        /// Выводит сообщение и считает число с клавиатуры.
        /// Если введено не число, NaN или бесконечность,
        /// выводит сообщение и завершает программу.
        /// </summary>
        /// <param name="message">Подсказка при вводе.</param>
        /// <returns>Введённое конечное число.</returns>
        static double GetDouble(string message)
        {
            Console.Write(message);
            string input = Console.ReadLine();

            if (!double.TryParse(input, out double result) || double.IsNaN(result) || double.IsInfinity(result))
            {
                Console.WriteLine("Ошибка: нужно ввести вещественное число.");
                Environment.Exit(1);
            }
            return result;
        }
    }
}
