using System;

namespace hm3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Упражнения 4.1 и 4.2 ===");
            Console.Write("Введите номер дня в году (от 1 до 365): ");
            string input = Console.ReadLine();

            try
            {
                int dayOfYear = Convert.ToInt32(input);
                if (dayOfYear < 1 || dayOfYear > 365)
                {
                    throw new ArgumentOutOfRangeException(nameof(dayOfYear), "Число должно быть от 1 до 365.");
                }
                int[] daysInMonths = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
                string[] monthNames = { 
                    "января", "февраля", "марта", "апреля", "мая", "июня", 
                    "июля", "августа", "сентября", "октября", "ноября", "декабря" 
                };

                int monthIndex = 0;
                int currentDay = dayOfYear;
                
                while (currentDay > daysInMonths[monthIndex])
                {
                    currentDay -= daysInMonths[monthIndex];
                    monthIndex++;
                }

                Console.WriteLine($"Число {dayOfYear} соответствует {currentDay} {monthNames[monthIndex]}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: Введено не число. Пожалуйста, введите целое число.");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.ReadLine();
        }
    }
}