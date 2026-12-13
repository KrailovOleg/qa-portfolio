using System;
using System.Globalization;

namespace EquationCalculator
{
    // Класс для передачи результатов между логикой и интерфейсом
    public class EquationResult
    {
        public double? D { get; set; }
        public double[]? Roots { get; set; }
        public string? ErrorMessage { get; set; }
    }

    // Класс с логикой расчета (его мы и будем тестировать)
    public static class EquationSolver
    {
        public static EquationResult Calculate(double a, double b, double c)
        {
            // Тест №5: Проверка ограничения коэффициентов
            if (Math.Abs(a) > 1000 || Math.Abs(b) > 1000 || Math.Abs(c) > 1000)
                return new EquationResult { ErrorMessage = "Коэффициенты должны быть не больше 1000 по модулю" };

            // Тест №4: Проверка, что a не равно 0
            if (a == 0)
                return new EquationResult { ErrorMessage = "a не может быть 0" };

            double d = b * b - 4 * a * c;

            // Тесты №3 и №9: Дискриминант меньше нуля
            if (d < 0)
                return new EquationResult { D = d, Roots = Array.Empty<double>() };

            // Тест №2: Дискриминант равен нулю
            if (d == 0)
                return new EquationResult { D = d, Roots = new[] { -b / (2 * a) } };

            // Тесты №1, 6, 7: Два корня
            double x1 = (-b + Math.Sqrt(d)) / (2 * a);
            double x2 = (-b - Math.Sqrt(d)) / (2 * a);
            return new EquationResult { D = d, Roots = new[] { x1, x2 } };
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Калькулятор квадратных уравнений v1.0 ===");
                Console.WriteLine("1. Решить уравнение");
                Console.WriteLine("2. Просмотр теории");
                Console.WriteLine("3. Проверка знаний (Тест)");
                Console.WriteLine("0. Выход");
                Console.Write("\nВыберите пункт меню: ");

                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": SolveEquation(); break;
                    case "2": ShowTheory(); break;
                    case "3": KnowledgeCheck(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный выбор. Нажмите клавишу..."); Console.ReadKey(); break;
                }
            }
        }

        static void SolveEquation()
        {
            Console.Clear();
            try
            {
                double a = GetCoefficient("a");
                double b = GetCoefficient("b");
                double c = GetCoefficient("c");

                var result = EquationSolver.Calculate(a, b, c);

                if (!string.IsNullOrEmpty(result.ErrorMessage))
                {
                    Console.WriteLine($"Ошибка: {result.ErrorMessage}");
                }
                else if (result.Roots != null)
                {
                    Console.WriteLine($"\nДискриминант D = {result.D}");
                    if (result.Roots.Length == 2)
                        Console.WriteLine($"Корни: x1 = {Math.Round(result.Roots[0], 2)}, x2 = {Math.Round(result.Roots[1], 2)}");
                    else if (result.Roots.Length == 1)
                        Console.WriteLine($"Корень: x = {Math.Round(result.Roots[0], 2)}");
                    else
                        Console.WriteLine("D < 0, нет вещественных корней.");
                }
            }
            catch (FormatException)
            {
                // Тест 10: Обработка некорректного ввода
                Console.WriteLine("Ошибка: Введите корректные числа.");
            }
            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }

        static double GetCoefficient(string name)
        {
            Console.Write($"Введите коэффициент {name}: ");
            // Тесты 8 и 9: Поддержка точки и запятой
            string? input = Console.ReadLine()?.Replace(',', '.');
            return double.Parse(input ?? "0", CultureInfo.InvariantCulture);
        }

        static void ShowTheory()
        {
            Console.Clear();
            Console.WriteLine("--- Теория ---");
            Console.WriteLine("Вид: ax² + bx + c = 0. D = b² - 4ac.");
            Console.ReadKey();
        }

        static void KnowledgeCheck()
        {
            Console.Clear();
            Console.WriteLine("--- Проверка знаний ---");
            Console.WriteLine("Уравнение: x² - 5x + 6 = 0. Чему равен D?");
            if (Console.ReadLine() == "1") Console.WriteLine("Верно!");
            else Console.WriteLine("Ошибка. D = 1.");
            Console.ReadKey();
        }
    }
}