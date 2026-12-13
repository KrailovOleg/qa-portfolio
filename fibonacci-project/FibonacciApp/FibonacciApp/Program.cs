using System;
using System.Text;

namespace FibonacciApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("--- Программа вычисления чисел последовательности Фибоначчи ---");
            Console.WriteLine("Введите n (0-46) или 'выход':");

            while (true)
            {
                Console.Write("\nВведите n: ");
                string input = Console.ReadLine();

                if (string.Equals(input, "выход", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                try
                {
                    int n = ValidateAndParseInput(input);
                    int result = CalculateFibonacci(n);
                    Console.WriteLine($"Результат: {result}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }

        // Методы public static обязательны для юнит-тестов
        public static int ValidateAndParseInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new Exception("это не число.");

            if (input.Trim().Contains(" "))
                throw new Exception("введите 1 число.");

            if (input.Contains(".") || input.Contains(","))
                throw new Exception("требуется целое число.");

            if (!int.TryParse(input, out int n))
                throw new Exception("это не число.");

            if (n < 0)
                throw new Exception("номер не может быть отрицательным.");

            if (n > 46)
                throw new Exception("слишком большое значение.");

            return n;
        }

        public static int CalculateFibonacci(int n)
        {
            if (n == 0) return 0;
            if (n == 1) return 1;

            int a = 0;
            int b = 1;
            int result = 0;

            for (int i = 2; i <= n; i++)
            {
                result = a + b;
                a = b;
                b = result;
            }

            return result;
        }
    }
}