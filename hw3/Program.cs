using System;

namespace hm3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Задача 1. Проверка последовательности на возрастание ===");
            Task1();
            Console.WriteLine("\n");
            
            Console.WriteLine("=== Задача 2. Достоинство игральной карты ===");
            Task2();
            Console.WriteLine("\n");
            
            Console.WriteLine("=== Задача 3. Напитки по профессиям ===");
            Task3();
            Console.WriteLine("\n");
            
            Console.WriteLine("=== Задача 4. День недели ===");
            Task4();
            Console.WriteLine("\n");
            
            Console.WriteLine("=== Задача 5. Сумка с куклами ===");
            Task5();
            
            Console.ReadLine(); 
        }
        
        static void Task1()
        {
            int[] sequence = new int[10];
            Console.WriteLine("Введите 10 чисел для последовательности:");
            
            for (int i = 0; i < 10; i++)
            {
                Console.Write($"Число {i + 1}: ");
                sequence[i] = Convert.ToInt32(Console.ReadLine());
            }

            bool isAscending = true;
            for (int i = 0; i < sequence.Length - 1; i++)
            {
                if (sequence[i] >= sequence[i + 1])
                {
                    isAscending = false;
                    Console.WriteLine($"Последовательность не является возрастающей.");
                    Console.WriteLine($"Порядковый номер первого числа, нарушающего последовательность: {i + 2} (значение: {sequence[i + 1]})");
                    break; 
                }
            }

            if (isAscending)
            {
                Console.WriteLine("Последовательность является упорядоченной по возрастанию.");
            }
        }
        
        static void Task2()
        {
            Console.Write("Введите номер карты k (от 6 до 14): ");
            string input = Console.ReadLine();

            try
            {
                int k = Convert.ToInt32(input);

                if (k < 6 || k > 14)
                {
                    throw new ArgumentOutOfRangeException(nameof(k), "Номер карты должен быть в диапазоне от 6 до 14.");
                }

                string cardName = k switch
                {
                    11 => "Валет",
                    12 => "Дама",
                    13 => "Король",
                    14 => "Туз",
                    6 => "Шестерка",
                    7 => "Семерка",
                    8 => "Восьмерка",
                    9 => "Девятка",
                    10 => "Десятка",
                    _ => "Неизвестно"
                };

                Console.WriteLine($"Достоинство карты: {cardName}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: Введено не число. Пожалуйста, введите целое число.");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("[Блок finally выполнен]");
            }
        }
        
        static void Task3()
        {
            Console.Write("Введите вашу профессию/род занятий (на английском): ");
            string profession = Console.ReadLine();
            string normalizedProfession = profession.Trim().ToLower();
            string drink;
            switch (normalizedProfession)
            {
                case "jabroni":
                    drink = "Patron Tequila";
                    break;
                case "school counselor":
                    drink = "Anything with Alcohol";
                    break;
                case "programmer":
                    drink = "Hipster Craft Beer";
                    break;
                case "bike gang member":
                    drink = "Moonshine";
                    break;
                case "politician":
                    drink = "Your tax dollars";
                    break;
                case "rapper":
                    drink = "Cristal";
                    break;
                default:
                    drink = "Beer"; 
                    break;
            }

            Console.WriteLine($"Напиток: \"{drink}\"");
        }
        
        static void Task4()
        {
            Console.Write("Введите порядковый номер дня недели (1-7): ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int dayNumber))
            {
                string dayName;
                switch (dayNumber)
                {
                    case 1: dayName = "Понедельник"; break;
                    case 2: dayName = "Вторник"; break;
                    case 3: dayName = "Среда"; break;
                    case 4: dayName = "Четверг"; break;
                    case 5: dayName = "Пятница"; break;
                    case 6: dayName = "Суббота"; break;
                    case 7: dayName = "Воскресенье"; break;
                    default:
                        Console.WriteLine("Ошибка: Дня с таким номером не существует.");
                        return;
                }
                Console.WriteLine($"День недели: {dayName}");
            }
            else
            {
                Console.WriteLine("Ошибка: Введите корректное целое число.");
            }
        }
        
        static void Task5()
        {
            string[] toys = { "Car", "Hello Kitty", "Lego", "Barbie doll", "Ball", "Hello Kitty", "Barbie doll", "Teddy Bear" };
            
            int bagCount = 0; 

            Console.WriteLine("Массив игрушек: " + string.Join(", ", toys));
            foreach (string toy in toys)
            {
                if (toy == "Hello Kitty" || toy == "Barbie doll")
                {
                    bagCount++;
                }
            }

            Console.WriteLine($"Количество кукол в \"сумке\": {bagCount}");
        }
    }
}