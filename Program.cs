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
                        Console.WriteLine("Функция сложения не реализована");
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
    }
}