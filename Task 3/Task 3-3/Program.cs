using System;

namespace Task_3_3
{
    /// <summary>
    /// Задание 3-3, вариант 11. Цикл с параметром (for).
    /// Вычислить произведение P = (1 + 1/1) * (1 + 1/2) * ... * (1 + 1/n).
    /// Значение n вводится с клавиатуры с проверкой (n &gt;= 1).
    /// </summary>
    class Program
    {
        /// <summary>
        /// Основной алгоритм: считывает количество множителей n,
        /// вычисляет произведение и выводит результат.
        /// </summary>
        static void Main()
        {
            int n = GetNaturalNumber("Введите количество множителей n (n >= 1): ");

            double product = GetProduct(n);

            PrintResult(n, product);
        }

        /// <summary>
        /// Вычисляет произведение P = (1 + 1/1) * (1 + 1/2) * ... * (1 + 1/n) циклом for.
        /// </summary>
        /// <param name="n">Количество множителей.</param>
        /// <returns>Значение произведения.</returns>
        static double GetProduct(int n)
        {
            double product = 1;

            for (int i = 1; i <= n; i++)
            {
                product *= 1 + 1.0 / i;
            }

            return product;
        }

        /// <summary>
        /// Выводит найденное произведение и точное значение для проверки в Excel.
        /// </summary>
        /// <param name="n">Количество множителей.</param>
        /// <param name="product">Вычисленное произведение.</param>
        static void PrintResult(int n, double product)
        {
            Console.WriteLine();
            Console.WriteLine($"P = {product,10:F5}");
            Console.WriteLine($"Проверка: точное значение произведения (1 + 1/i) для i от 1 до {n} равно n + 1 = {n + 1}.");
        }

        /// <summary>
        /// Выводит подсказку и считывает натуральное число (n &gt;= 1).
        /// Если число введено неверно или оно меньше единицы,
        /// выводит сообщение и завершает программу.
        /// </summary>
        /// <param name="message">Подсказка при вводе.</param>
        /// <returns>Введённое натуральное число.</returns>
        static int GetNaturalNumber(string message)
        {
            Console.Write(message);
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int result) || result < 1)
            {
                Console.WriteLine("Ошибка: нужно ввести целое число не меньше 1.");
                Environment.Exit(1);
            }
            return result;
        }
    }
}
