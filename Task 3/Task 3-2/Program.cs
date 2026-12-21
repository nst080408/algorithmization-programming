using System;

namespace Task_3_2
{
    /// <summary>
    /// Задание 3-2, вариант 11. Цикл с постусловием (do..while).
    /// Вводить целые числа, пока их среднее арифметическое не превысит 10.
    /// Вывести количество введённых чисел.
    /// Условие проверяется после тела цикла, поэтому первое число
    /// запрашивается гарантированно.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Значение, которое должно превысить среднее арифметическое введённых чисел.
        /// </summary>
        const double Limit = 10;

        /// <summary>
        /// Основной алгоритм: читает числа, накапливает их сумму и количество,
        /// повторяет ввод, пока среднее арифметическое не превысит 10, и выводит результат.
        /// </summary>
        static void Main()
        {
            Console.WriteLine($"Вводите целые числа. Ввод закончится, когда среднее арифметическое превысит {Limit:F0}.");

            long sum = 0;
            int count = 0;

            do
            {
                int value = GetInt("Введите целое число: ");

                sum += value;
                count++;
            }
            while (GetAverage(sum, count) <= Limit);

            PrintResult(count, sum, GetAverage(sum, count));
        }

        /// <summary>
        /// Вычисляет среднее арифметическое введённых чисел.
        /// </summary>
        /// <param name="sum">Сумма введённых чисел.</param>
        /// <param name="count">Количество введённых чисел.</param>
        /// <returns>Среднее арифметическое.</returns>
        static double GetAverage(long sum, int count)
        {
            return (double)sum / count;
        }

        /// <summary>
        /// Выводит количество введённых чисел, их сумму и среднее арифметическое.
        /// </summary>
        /// <param name="count">Количество введённых чисел.</param>
        /// <param name="sum">Сумма введённых чисел.</param>
        /// <param name="average">Среднее арифметическое введённых чисел.</param>
        static void PrintResult(int count, long sum, double average)
        {
            Console.WriteLine();
            Console.WriteLine($"Количество введённых чисел: {count}");
            Console.WriteLine($"Сумма введённых чисел: {sum}");
            Console.WriteLine($"Среднее арифметическое: {average:F3}");
        }

        /// <summary>
        /// Выводит подсказку и считывает целое число.
        /// Если число введено неверно, выводит сообщение и завершает программу.
        /// </summary>
        /// <param name="message">Подсказка при вводе.</param>
        /// <returns>Введённое целое число.</returns>
        static int GetInt(string message)
        {
            Console.Write(message);
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int result))
            {
                Console.WriteLine("Ошибка: целое число введено неверно.");
                Environment.Exit(1);
            }
            return result;
        }
    }
}
