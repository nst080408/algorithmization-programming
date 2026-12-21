using System;

namespace Task_2_1
{
    /// <summary>
    /// Задание 2-1, вариант 11.
    /// Вычислить объём и площадь полной поверхности цилиндра по радиусу
    /// основания и высоте ИЛИ конуса по радиусу основания и образующей.
    /// Выбор вычисления делает пользователь с помощью перечисления Action.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Тип вычисления, который выбирает пользователь.
        /// </summary>
        enum Action
        {
            /// <summary>Значение по умолчанию: выбор ещё не сделан.</summary>
            None = 0,
            /// <summary>Цилиндр: известны радиус основания и высота.</summary>
            Cylinder = 1,
            /// <summary>Конус: известны радиус основания и образующая.</summary>
            Cone = 2
        }

        /// <summary>
        /// Основная программа: считывает данные и вызывает методы
        /// вычисления для выбранной фигуры.
        /// </summary>
        static void Main()
        {
            Action actionType = GetActionType();

            switch (actionType)
            {
                case Action.Cylinder:
                    {
                        double radius = GetPositiveDouble("Введите радиус основания цилиндра r: ");
                        double height = GetPositiveDouble("Введите высоту цилиндра h: ");

                        Console.WriteLine("Объём цилиндра V = " + GetCylinderVolume(radius, height));
                        Console.WriteLine("Площадь полной поверхности цилиндра S = " + GetCylinderSurface(radius, height));
                        break;
                    }
                case Action.Cone:
                    {
                        double radius = GetPositiveDouble("Введите радиус основания конуса r: ");
                        double slant = GetPositiveDouble("Введите образующую конуса l: ");

                        // ОДЗ: иначе высота конуса не имеет смысла.
                        if (slant <= radius)
                        {
                            Console.WriteLine("Ошибка: образующая конуса должна быть больше радиуса основания.");
                            Environment.Exit(1);
                        }

                        Console.WriteLine("Объём конуса V = " + GetConeVolume(radius, slant));
                        Console.WriteLine("Площадь полной поверхности конуса S = " + GetConeSurface(radius, slant));
                        break;
                    }
                case Action.None:
                    Console.WriteLine("Ошибка: тип вычисления не выбран.");
                    break;
                default:
                    Console.WriteLine("Ошибка: тип вычисления выбран неверно.");
                    break;
            }
        }

        /// <summary>
        /// Предлагает выбрать тип вычисления и считывает ответ пользователя.
        /// Если ответ неверный, выводит сообщение и завершает программу.
        /// </summary>
        /// <returns>Выбранный тип вычисления.</returns>
        static Action GetActionType()
        {
            Console.WriteLine("Выберите тип вычисления:");
            Console.WriteLine((int)Action.Cylinder + " - " + Action.Cylinder
                + " (цилиндр: радиус основания и высота)");
            Console.WriteLine((int)Action.Cone + " - " + Action.Cone
                + " (конус: радиус основания и образующая)");
            Console.Write("Ваш выбор: ");

            string input = Console.ReadLine();
            if (!Enum.TryParse(input, true, out Action result) || result == Action.None
                || !Enum.IsDefined(typeof(Action), result))
            {
                Console.WriteLine("Ошибка: нужно ввести 1 или 2 либо имя значения перечисления Action.");
                Environment.Exit(1);
            }
            return result;
        }

        /// <summary>
        /// Выводит сообщение и считывает число с клавиатуры.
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
        /// Считывает число и проверяет, что оно положительное.
        /// </summary>
        /// <param name="message">Подсказка при вводе.</param>
        /// <returns>Введённое положительное число.</returns>
        static double GetPositiveDouble(string message)
        {
            double result = GetDouble(message);
            if (result <= 0)
            {
                Console.WriteLine("Ошибка: значение должно быть положительным.");
                Environment.Exit(1);
            }
            return result;
        }

        /// <summary>
        /// Вычисляет объём цилиндра: V = pi * r^2 * h.
        /// </summary>
        /// <param name="radius">Радиус основания.</param>
        /// <param name="height">Высота.</param>
        /// <returns>Объём цилиндра.</returns>
        static double GetCylinderVolume(double radius, double height)
        {
            return Math.PI * radius * radius * height;
        }

        /// <summary>
        /// Вычисляет площадь полной поверхности цилиндра: S = 2 * pi * r * (r + h).
        /// </summary>
        /// <param name="radius">Радиус основания.</param>
        /// <param name="height">Высота.</param>
        /// <returns>Площадь полной поверхности цилиндра.</returns>
        static double GetCylinderSurface(double radius, double height)
        {
            return 2 * Math.PI * radius * (radius + height);
        }

        /// <summary>
        /// Вычисляет высоту конуса по радиусу и образующей: h = sqrt(l^2 - r^2).
        /// </summary>
        /// <param name="radius">Радиус основания.</param>
        /// <param name="slant">Образующая.</param>
        /// <returns>Высота конуса.</returns>
        static double GetConeHeight(double radius, double slant)
        {
            return Math.Sqrt(slant * slant - radius * radius);
        }

        /// <summary>
        /// Вычисляет объём конуса: V = pi * r^2 * h / 3.
        /// </summary>
        /// <param name="radius">Радиус основания.</param>
        /// <param name="slant">Образующая.</param>
        /// <returns>Объём конуса.</returns>
        static double GetConeVolume(double radius, double slant)
        {
            return Math.PI * radius * radius * GetConeHeight(radius, slant) / 3;
        }

        /// <summary>
        /// Вычисляет площадь полной поверхности конуса: S = pi * r * (r + l).
        /// </summary>
        /// <param name="radius">Радиус основания.</param>
        /// <param name="slant">Образующая.</param>
        /// <returns>Площадь полной поверхности конуса.</returns>
        static double GetConeSurface(double radius, double slant)
        {
            return Math.PI * radius * (radius + slant);
        }
    }
}
