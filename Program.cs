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
                        Divide();
                        break();
                    case "7":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }
            }
        }

        static void Divide()
        {
            try
            {
                // Проверяем, были ли введены значения
                if (A == 0 && B == 0)
                {
                    Console.WriteLine("Сначала введите A и B используя пункты 1 и 2 меню!");
                    Console.WriteLine("Для демонстрации используем тестовые значения: A=10, B=2");
                    
                    double testA = 10;
                    double testB = 2;
                    
                    // Проверка деления на ноль
                    if (testB == 0)
                    {
                        Console.WriteLine("Ошибка: деление на ноль невозможно!");
                        return;
                    }
                    
                    double result = testA / testB;
                    Console.WriteLine($"=== Деление (тестовый режим) ===");
                    Console.WriteLine($"{testA} / {testB} = {result}");
                    Console.WriteLine($"=================================");
                }
                else
                {
                    // Проверка деления на ноль
                    if (B == 0)
                    {
                        Console.WriteLine("Ошибка: деление на ноль невозможно!");
                        return;
                    }
                    
                    double result = A / B;
                    Console.WriteLine($"=== Деление ===");
                    Console.WriteLine($"{A} / {B} = {result}");
                    Console.WriteLine($"===============");
                }
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Ошибка: деление на ноль!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при делении: {ex.Message}");
            }
        }
    }
}