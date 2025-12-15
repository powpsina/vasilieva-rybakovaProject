using System;

namespace CalculatorApp
{
    class Program
    {
        static double A = 0, B = 0;
        
        static void Main(string[] args)
        {
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("Меню:");
                Console.WriteLine("1. Ввести А");
                Console.WriteLine("2. Ввести В");
                Console.WriteLine("3. Выполнить операцию '+'");
                Console.WriteLine("4. Выполнить операцию '-'");
                Console.WriteLine("5. Выполнить операцию '*'");
                Console.WriteLine("6. Выполнить операцию '/'");
                Console.WriteLine("7. Выход");
                Console.Write("Выберите пункт меню: ");
                
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Функция ввода А не реализована");
                        break;
                    case "2":
                        Console.WriteLine("Функция ввода В не реализована");
                        break;
                    case "3":
                        Add();
                        break;
                    case "4":
                        Console.WriteLine("Функция вычитания не реализована");
                        break;
                    case "5":
                        Console.WriteLine("Функция умножения не реализована");
                        break;
                    case "6":
                        Console.WriteLine("Функция деления не реализована");
                        break;
                    case "7":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }
            }
        }

        static void Add()
        {
            // Для тестирования можно временно задать значения
            // В финальной версии они будут введены пользователем
            if (A == 0 && B == 0)
            {
                Console.WriteLine("Значения по умолчанию: A=0, B=0");
                Console.WriteLine("В финальной версии используйте пункты 1 и 2 для ввода");
            }
            
            double result = A + B;
            Console.WriteLine($"=== Сложение ===");
            Console.WriteLine($"{A} + {B} = {result}");
            Console.WriteLine($"================");
        }
    }
}