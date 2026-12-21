using System;

namespace Task_2_2
{
    /// <summary>
    /// Задание 2-2, вариант 11.
    /// Дан возраст человека. Вывести категорию билета:
    /// до 7 лет - «Бесплатно», 7-18 лет - «Школьный»,
    /// 18-65 лет - «Взрослый», старше 65 лет - «Пенсионный».
    /// </summary>
    class Program
    {
        /// <summary>Верхняя граница возраста, который ещё возможен.</summary>
        const int MaxAge = 120;

        /// <summary>
        /// Основная программа: считывает возраст и выводит категорию билета.
        /// </summary>
        static void Main()
        {
            int age = GetAge();
            Console.WriteLine("Категория билета для возраста " + age + " лет: " + GetTicketCategory(age));
        }

        /// <summary>
        /// Выводит сообщение и считывает возраст с клавиатуры.
        /// Проверяет допустимость: возраст - целое число от 0 до MaxAge.
        /// Если ввод неверный, выводит сообщение и завершает программу.
        /// </summary>
        /// <returns>Введённый возраст.</returns>
        static int GetAge()
        {
            Console.Write("Введите возраст человека (полных лет): ");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int age))
            {
                Console.WriteLine("Ошибка: возраст нужно ввести целым числом.");
                Environment.Exit(1);
            }

            if (age < 0 || age > MaxAge)
            {
                Console.WriteLine("Ошибка: возраст не может быть отрицательным или больше " + MaxAge + " лет.");
                Environment.Exit(1);
            }

            return age;
        }

        /// <summary>
        /// Определяет категорию билета по возрасту.
        /// Границы относятся к старшей категории: 7 лет - уже школьник,
        /// 18 лет - уже взрослый, 65 лет - ещё взрослый, с 66 лет - пенсионер.
        /// Код категории находится оператором if-else,
        /// текст категории выбирается оператором switch.
        /// </summary>
        /// <param name="age">Возраст человека.</param>
        /// <returns>Название категории билета.</returns>
        static string GetTicketCategory(int age)
        {
            // 0 - бесплатный билет: это значение по умолчанию для возраста младше 7 лет,
            // остальные коды категории выбираются во вложенном if-else.
            int code = 0;

            if (age >= 7)
            {
                if (age <= 17)
                {
                    code = 1;
                }
                else if (age <= 65)
                {
                    code = 2;
                }
                else
                {
                    code = 3;
                }
            }

            switch (code)
            {
                case 0: return "Бесплатно";
                case 1: return "Школьный";
                case 2: return "Взрослый";
                default: return "Пенсионный";
            }
        }
    }
}
