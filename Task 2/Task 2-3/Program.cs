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

            double a1, b1, c1;
            string action;

            if (a < b && b < c)
            {
                action = "Условие a < b < c выполняется: числа удвоены";
                a1 = 2 * a; b1 = 2 * b; c1 = 2 * c;
            }
            else if (a > b && b > c)
            {
                action = "Условие a > b > c выполняется: числа возведены в квадрат";
                a1 = a * a; b1 = b * b; c1 = c * c;

                // Проверка переполнения типа double.
                if (double.IsInfinity(a1) || double.IsInfinity(b1) || double.IsInfinity(c1))
                {
                    Console.WriteLine("Предупреждение: при возведении в квадрат произошло переполнение double.");
                }
            }
            else
            {
                action = "Ни одно из условий не выполняется: числа заменены модулями";
                a1 = Math.Abs(a); b1 = Math.Abs(b); c1 = Math.Abs(c);
            }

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

            double result;
            if (!double.TryParse(input, out result) || double.IsNaN(result) || double.IsInfinity(result))
            {
                Console.WriteLine("Ошибка: нужно ввести вещественное число.");
                Environment.Exit(1);
            }
            return result;
        }
    }
}
