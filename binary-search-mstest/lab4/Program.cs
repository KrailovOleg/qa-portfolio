using System;
using lab4;

namespace lab4
{
    class Program
    {
        private static readonly char[] Separators = [' ', ','];

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Write("Введите элементы массива через пробел (целые числа): ");
            string line = Console.ReadLine() ?? "";
            string[] parts = line.Split(Separators, StringSplitOptions.RemoveEmptyEntries);
            int[] M;
            try
            {
                M = Array.ConvertAll(parts, int.Parse);
                Array.Sort(M);
                Console.Write("Отсортированный массив: [ ");
                for (int i = 0; i < M.Length; i++)
                    Console.Write(i < M.Length - 1 ? $"{M[i]}, " : $"{M[i]} ");
                Console.WriteLine("]");
                Console.Write("Введите ключ поиска Key: ");
                if (!int.TryParse(Console.ReadLine(), out int key))
                {
                    Console.WriteLine("Ошибка: ключ должен быть целым числом.");
                    return;
                }
                int index = BinarySearch.Search(M, key, out int iterations);
                Console.WriteLine($"\nКоличество итераций: {iterations}");
                if (index >= 0)
                    Console.WriteLine($"Элемент {key} найден по индексу {index} (M[{index}] = {M[index]})");
                else
                    Console.WriteLine($"Элемент {key} не найден в массиве (возвращено -1)");
            }
            catch
            {
                Console.WriteLine("Ошибка: введены некорректные числа.");
            }
        }
    }
}