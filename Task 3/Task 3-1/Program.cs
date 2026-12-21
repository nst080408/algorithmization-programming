using System;

namespace Task_3_1
{
    /// <summary>
    /// Задание 3-1, вариант 11. Циклический вычислительный процесс.
    /// Расчёт функции y на отрезке [left, right] с шагом step и проверкой
    /// области допустимых значений.
    /// Формула: y = (a * x^2 + 3/5 * b * |x|) / (c + sqrt(x^2 - 4)), где a = 3, b = 1, c = 2.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Коэффициент a расчётной формулы (по варианту задания).
        /// </summary>
        const double A = 3;

        /// <summary>
        /// Коэффициент b расчётной формулы (по варианту задания).
        /// </summary>
        const double B = 1;

        /// <summary>
        /// Коэффициент c расчётной формулы (по варианту задания).
        /// </summary>
        const double C = 2;

        /// <summary>
        /// Минимально допустимое значение квадрата аргумента: x * x &gt;= 4,
        /// иначе подкоренное выражение x^2 - 4 отрицательно.
        /// </summary>
        const double MinSquare = 4;

        /// <summary>
        /// Сообщение для точки, в которой функция не определена.
        /// </summary>
        const string NoValue = "Нет значения";

        /// <summary>
        /// Основной алгоритм: считывает границы отрезка и шаг, проверяет их
        /// и выводит таблицу значений x, y.
        /// </summary>
        static void Main()
        {
            double left = GetDouble("Введите левую границу отрезка: ");
            double right = GetDouble("Введите правую границу отрезка: ");

            CheckRange(left, right);

            double step = GetPositiveNumber("Введите шаг (step > 0): ");

            Console.WriteLine();
            Console.WriteLine("y = (a * x^2 + 3/5 * b * |x|) / (c + sqrt(x^2 - 4)), a = 3, b = 1, c = 2");
            Console.WriteLine($"{"x",10}{"y",14}");
            Console.WriteLine(new string('-', 24));

            Iterate(left, right, step);
        }

        /// <summary>
        /// Проверяет, что левая граница отрезка меньше правой (left &lt; right).
        /// Если проверка не пройдена, выводит сообщение и завершает программу.
        /// </summary>
        /// <param name="left">Левая граница отрезка.</param>
        /// <param name="right">Правая граница отрезка.</param>
        static void CheckRange(double left, double right)
        {
            if (left >= right)
            {
                Console.WriteLine("Ошибка: левая граница отрезка должна быть меньше правой.");
                Environment.Exit(1);
            }
        }

        /// <summary>
        /// Обходит точки отрезка [left, right] с шагом step и выводит таблицу x, y.
        /// Если функция в точке не определена, вместо y печатает сообщение «Нет значения».
        /// </summary>
        /// <param name="left">Левая граница отрезка.</param>
        /// <param name="right">Правая граница отрезка.</param>
        /// <param name="step">Шаг изменения аргумента.</param>
        static void Iterate(double left, double right, double step)
        {
            double x = left;

            while (x <= right)
            {
                if (IsExist(x))
                {
                    Console.WriteLine($"{x,10:F3}{GetResult(x),14:F5}");
                }
                else
                {
                    Console.WriteLine($"{x,10:F3}{NoValue,14}");
                }

                x += step;
            }
        }

        /// <summary>
        /// Проверяет область допустимых значений функции: подкоренное выражение
        /// x^2 - 4 неотрицательно, а знаменатель не равен нулю.
        /// </summary>
        /// <param name="x">Точка, в которой проверяется область определения.</param>
        /// <returns>True, если функция в точке определена.</returns>
        static bool IsExist(double x)
        {
            return (x * x >= MinSquare) && (Math.Abs(GetDenominator(x)) > double.Epsilon);
        }

        /// <summary>
        /// Вычисляет знаменатель функции: c + sqrt(x^2 - 4).
        /// </summary>
        /// <param name="x">Аргумент функции.</param>
        /// <returns>Значение знаменателя.</returns>
        static double GetDenominator(double x)
        {
            return C + Math.Sqrt(x * x - MinSquare);
        }

        /// <summary>
        /// Вычисляет значение функции:
        /// y = (a * x^2 + 3/5 * b * |x|) / (c + sqrt(x^2 - 4)).
        /// Метод вызывается только для точек, прошедших проверку IsExist.
        /// </summary>
        /// <param name="x">Аргумент функции.</param>
        /// <returns>Значение функции в точке x.</returns>
        static double GetResult(double x)
        {
            return (A * x * x + 3.0 / 5.0 * B * Math.Abs(x)) / GetDenominator(x);
        }

        /// <summary>
        /// Выводит подсказку и считывает число.
        /// Если число введено неверно, выводит сообщение и завершает программу.
        /// </summary>
        /// <param name="message">Подсказка при вводе.</param>
        /// <returns>Введённое число.</returns>
        static double GetDouble(string message)
        {
            Console.Write(message);
            string input = Console.ReadLine();

            if (!double.TryParse(input, out double result))
            {
                Console.WriteLine("Ошибка: число введено неверно.");
                Environment.Exit(1);
            }
            return result;
        }

        /// <summary>
        /// Считывает число и проверяет, что оно положительное (step &gt; 0).
        /// Если проверка не пройдена, выводит сообщение и завершает программу.
        /// </summary>
        /// <param name="message">Подсказка при вводе.</param>
        /// <returns>Введённое положительное число.</returns>
        static double GetPositiveNumber(string message)
        {
            double result = GetDouble(message);

            if (result <= 0)
            {
                Console.WriteLine("Ошибка: шаг должен быть положительным.");
                Environment.Exit(1);
            }
            return result;
        }
    }
}
