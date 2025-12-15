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
                        EnterA();
                        break;
                    case "2":
                        EnterB();
                        break;
                    case "3":
                        Add();
                        break;
                    case "4":
                        Subtract();
                        break;
                    case "5":
                        Multiply();
                        break;
                    case "6":
                        Divide();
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

        static void EnterA()
                {
                    try
                    {
                        Console.Write("Введите значение A: ");
                        string input = Console.ReadLine();
                        A = Convert.ToDouble(input);
                        Console.WriteLine($"Значение A установлено: {A}");
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Ошибка! Введите число.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Произошла ошибка: {ex.Message}");
                    }
                }

            static void EnterB()
                {
                    try
                    {
                        Console.Write("Введите значение B: ");
                        string input = Console.ReadLine();
                        B = Convert.ToDouble(input);
                        Console.WriteLine($"Значение B установлено: {B}");
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Ошибка! Введите число.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Произошла ошибка: {ex.Message}");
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

        static void Subtract()
        {
            try
            {
                // Проверяем, были ли введены значения
                if (A == 0 && B == 0)
                {
                    Console.WriteLine("Сначала введите A и B используя пункты 1 и 2 меню!");
                    Console.WriteLine("Для демонстрации используем тестовые значения: A=10, B=3");
                    
                    double testA = 10;
                    double testB = 3;
                    double result = testA - testB;
                    
                    Console.WriteLine($"=== Вычитание (тестовый режим) ===");
                    Console.WriteLine($"{testA} - {testB} = {result}");
                    Console.WriteLine($"==================================");
                }
                else
                {
                    double result = A - B;
                    Console.WriteLine($"=== Вычитание ===");
                    Console.WriteLine($"{A} - {B} = {result}");
                    Console.WriteLine($"=================");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при вычитании: {ex.Message}");
            }
        }

        static void Multiply()
        {
            try
            {
                // Проверяем, были ли введены значения
                if (A == 0 && B == 0)
                {
                    Console.WriteLine("Сначала введите A и B используя пункты 1 и 2 меню!");
                    Console.WriteLine("Для демонстрации используем тестовые значения: A=5, B=4");
                    
                    double testA = 5;
                    double testB = 4;
                    double result = testA * testB;
                    
                    Console.WriteLine($"=== Умножение (тестовый режим) ===");
                    Console.WriteLine($"{testA} * {testB} = {result}");
                    Console.WriteLine($"==================================");
                }
                else
                {
                    double result = A * B;
                    Console.WriteLine($"=== Умножение ===");
                    Console.WriteLine($"{A} * {B} = {result}");
                    Console.WriteLine($"=================");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при умножении: {ex.Message}");
            }
        }

        static void Divide()
        {
            try
            {
                if (A == 0 && B == 0)
                {
                    Console.WriteLine("Сначала введите A и B используя пункты 1 и 2 меню!");
                    Console.WriteLine("Для демонстрации используем тестовые значения: A=10, B=2");
                    
                    double testA = 10;
                    double testB = 2;
                    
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