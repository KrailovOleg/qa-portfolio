using System;
using System.Collections.Generic;

namespace ТестированиеЦиклов
{
    //  1.1 - Сумма положительных элементов (цикл for)
    public static class Task1_SumPositive
    {
        /// Возвращает сумму положительных элементов массива.
        /// Цикл for
        public static int SumPositive(int[] arr)
        {
            if (arr == null || arr.Length == 0)
                return 0;

            int sum = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] > 0)
                    sum += arr[i];
            }
            return sum;
        }
    }

    //  1.2 — Бинарный поиск (цикл while)
    public static class Task2_BinarySearch
    {
        /// Бинарный поиск элемента target в отсортированном массиве arr.
        /// Возвращает индекс элемента, или -1 если не найден.
        /// Цикл типа while
        public static int BinarySearch(int[] arr, int target)
        {
            if (arr == null || arr.Length == 0)
                return -1;

            int left = 0;
            int right = arr.Length - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;

                if (arr[mid] == target)
                    return mid;
                else if (arr[mid] < target)
                    left = mid + 1;
                else
                    right = mid - 1;
            }
            return -1;
        }
    }

    //  2.1 — Пузырьковая сортировка (вложенные циклы)
    public static class Task3_BubbleSort
    {
        /// Сортировка массива методом пузырька (по возрастанию).
        /// Вложенные циклы for
        public static int[] BubbleSort(int[] arr)
        {
            if (arr == null || arr.Length == 0)
                return arr;

            int[] result = (int[])arr.Clone();
            int n = result.Length;

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - 1 - i; j++)
                {
                    if (result[j] > result[j + 1])
                    {
                        int temp = result[j];
                        result[j] = result[j + 1];
                        result[j + 1] = temp;
                    }
                }
            }
            return result;
        }
    }

    //  2.2 — Суммирование элементов матрицы по столбцам
    public static class Task4_MatrixColumnSum
    {
        /// Возвращает массив сумм по каждому столбцу матрицы.
        /// Вложенные циклы for
        public static int[] ColumnSums(int[,] matrix)
        {
            if (matrix == null)
                return Array.Empty<int>();

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[] sums = new int[cols];

            for (int j = 0; j < cols; j++)
            {
                for (int i = 0; i < rows; i++)
                {
                    sums[j] += matrix[i, j];
                }
            }
            return sums;
        }
    }

    //  Тесты — реализация по методике «белого ящика»
    class Tests
    {
        static int passed = 0;
        static int failed = 0;

        static void Assert(string name, bool condition, string details = "")
        {
            if (condition)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"  [PASS] {name}");
                passed++;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  [FAIL] {name}" + (details != "" ? $" — {details}" : ""));
                failed++;
            }
            Console.ResetColor();
        }

        static bool ArraysEqual(int[] a, int[] b)
        {
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++)
                if (a[i] != b[i]) return false;
            return true;
        }

        // 1.1  Тесты SumPositive (цикл for, простой цикл)
        static void TestSumPositive()
        {
            Console.WriteLine("\n╔══════════════════════════════════════════╗");
            Console.WriteLine("║  1.1 — Сумма положительных элементов     ║");
            Console.WriteLine("╚══════════════════════════════════════════╝");
            Console.WriteLine("  Методика: тесты простого цикла (белый ящик)\n");

            // Тест 1: пропустить цикл полностью (n = 0, пустой массив)
            Console.WriteLine("  [Тест 1] Пропуск цикла (пустой массив, n=0)");
            Assert("SumPositive([])  == 0",
                Task1_SumPositive.SumPositive(new int[] { }) == 0);

            // Тест 2: только один проход (n = 1)
            Console.WriteLine("\n  [Тест 2] Один проход (n=1)");
            Assert("SumPositive([5]) == 5",
                Task1_SumPositive.SumPositive(new int[] { 5 }) == 5);
            Assert("SumPositive([-3]) == 0  (отрицательный)",
                Task1_SumPositive.SumPositive(new int[] { -3 }) == 0);

            // Тест 3: двойной проход (n = 2)
            Console.WriteLine("\n  [Тест 3] Два прохода (n=2)");
            Assert("SumPositive([3, 4]) == 7",
                Task1_SumPositive.SumPositive(new int[] { 3, 4 }) == 7);
            Assert("SumPositive([-1, 2]) == 2",
                Task1_SumPositive.SumPositive(new int[] { -1, 2 }) == 2);

            // Тест 4: m проходов, m < n (n = 6, m = 3)
            Console.WriteLine("\n  [Тест 4] m=3 проходов (m < n=6), все положительные");
            // Проверяем частичный диапазон: передаём массив длиной 3
            Assert("SumPositive([1,2,3]) == 6",
                Task1_SumPositive.SumPositive(new int[] { 1, 2, 3 }) == 6);

            // Тест 5: n-1 проходов (n = 6 → 5 элементов)
            Console.WriteLine("\n  [Тест 5] n-1 проходов (5 элементов из 6)");
            Assert("SumPositive([1,2,3,4,5]) == 15",
                Task1_SumPositive.SumPositive(new int[] { 1, 2, 3, 4, 5 }) == 15);

            // Тест 6: ровно n проходов (n = 6)
            Console.WriteLine("\n  [Тест 6] Ровно n=6 проходов");
            Assert("SumPositive([1,-2,3,-4,5,6]) == 15",
                Task1_SumPositive.SumPositive(new int[] { 1, -2, 3, -4, 5, 6 }) == 15);

            // Тест 7: n+1 проходов (7 элементов)
            Console.WriteLine("\n  [Тест 7] n+1=7 проходов");
            Assert("SumPositive([1,2,3,4,5,6,7]) == 28",
                Task1_SumPositive.SumPositive(new int[] { 1, 2, 3, 4, 5, 6, 7 }) == 28);

            // Дополнительный тест: все отрицательные
            Console.WriteLine("\n  [Доп.] Все элементы отрицательные");
            Assert("SumPositive([-1,-2,-3]) == 0",
                Task1_SumPositive.SumPositive(new int[] { -1, -2, -3 }) == 0);

            // Дополнительный тест: нули
            Console.WriteLine("\n  [Доп.] Массив из нулей");
            Assert("SumPositive([0,0,0]) == 0",
                Task1_SumPositive.SumPositive(new int[] { 0, 0, 0 }) == 0);
        }

        // ─────────────────────────────────────────────────────────
        // 1.2  Тесты BinarySearch (цикл while, простой цикл)
        // ─────────────────────────────────────────────────────────
        static void TestBinarySearch()
        {
            Console.WriteLine("\n╔══════════════════════════════════════════╗");
            Console.WriteLine("║  1.2 — Бинарный поиск (while)            ║");
            Console.WriteLine("╚══════════════════════════════════════════╝");
            Console.WriteLine("  Методика: тесты простого цикла (белый ящик)\n");

            int[] arr = { 1, 3, 5, 7, 9, 11, 13 }; // n=7

            // Тест 1: пропуск цикла (пустой массив)
            Console.WriteLine("  [Тест 1] Пропуск цикла (пустой массив)");
            Assert("BinarySearch([], 5) == -1",
                Task2_BinarySearch.BinarySearch(new int[] { }, 5) == -1);

            // Тест 2: один проход (массив из 1 элемента)
            Console.WriteLine("\n  [Тест 2] Один проход (n=1)");
            Assert("BinarySearch([7], 7) == 0",
                Task2_BinarySearch.BinarySearch(new int[] { 7 }, 7) == 0);
            Assert("BinarySearch([7], 99) == -1",
                Task2_BinarySearch.BinarySearch(new int[] { 7 }, 99) == -1);

            // Тест 3: два прохода (массив из 3 элементов, ищем крайний)
            Console.WriteLine("\n  [Тест 3] Два прохода (n=3)");
            Assert("BinarySearch([1,3,5], 1) == 0",
                Task2_BinarySearch.BinarySearch(new int[] { 1, 3, 5 }, 1) == 0);
            Assert("BinarySearch([1,3,5], 5) == 2",
                Task2_BinarySearch.BinarySearch(new int[] { 1, 3, 5 }, 5) == 2);

            // Тест 4: m проходов, m < n (элемент в середине)
            Console.WriteLine("\n  [Тест 4] m проходов, m < n (средний элемент)");
            Assert("BinarySearch(arr, 7) — mid hit",
                Task2_BinarySearch.BinarySearch(arr, 7) == 3);

            // Тест 5: n-1 проходов (поиск предпоследнего/последнего)
            Console.WriteLine("\n  [Тест 5] n-1 итераций (правый край)");
            Assert("BinarySearch(arr, 11) != -1",
                Task2_BinarySearch.BinarySearch(arr, 11) != -1);

            // Тест 6: ровно n проходов (элемент не найден)
            Console.WriteLine("\n  [Тест 6] Максимальное число итераций (элемент отсутствует)");
            Assert("BinarySearch(arr, 2) == -1  (не существует)",
                Task2_BinarySearch.BinarySearch(arr, 2) == -1);

            // Тест 7: n+1 (массив n+1 элемент, поиск несуществующего)
            int[] arr8 = { 1, 3, 5, 7, 9, 11, 13, 15 };
            Console.WriteLine("\n  [Тест 7] n+1 элементов, поиск несуществующего");
            Assert("BinarySearch(arr8, 6) == -1",
                Task2_BinarySearch.BinarySearch(arr8, 6) == -1);

            // Дополнительный: поиск первого и последнего элемента
            Console.WriteLine("\n  [Доп.] Граничные элементы массива");
            Assert("BinarySearch(arr, 1) == 0  (первый)",
                Task2_BinarySearch.BinarySearch(arr, 1) == 0);
            Assert("BinarySearch(arr, 13) == 6  (последний)",
                Task2_BinarySearch.BinarySearch(arr, 13) == 6);
        }

        // 2.1  Тесты BubbleSort (вложенные циклы)
        static void TestBubbleSort()
        {
            Console.WriteLine("\n╔══════════════════════════════════════════╗");
            Console.WriteLine("║  2.1 — Пузырьковая сортировка            ║");
            Console.WriteLine("╚══════════════════════════════════════════╝");
            Console.WriteLine("  Методика: тесты вложенных циклов (внутренний → внешний)\n");

            // ---- Шаг 1: тестируем внутренний цикл (внешний = 1 итерация) ----
            Console.WriteLine("  [Шаг 1] Внутренний цикл при внешнем i=0 (2 элемента)");
            Assert("BubbleSort([2,1]) == [1,2]",
                ArraysEqual(Task3_BubbleSort.BubbleSort(new int[] { 2, 1 }),
                            new int[] { 1, 2 }));
            Assert("BubbleSort([1,2]) == [1,2]  (уже отсортирован)",
                ArraysEqual(Task3_BubbleSort.BubbleSort(new int[] { 1, 2 }),
                            new int[] { 1, 2 }));

            // ---- Шаг 2: добавляем тесты граничных значений (пустой, 1 элемент) ----
            Console.WriteLine("\n  [Шаг 2] Граничные значения внутреннего цикла");
            Assert("BubbleSort([]) == []  (пустой массив)",
                ArraysEqual(Task3_BubbleSort.BubbleSort(new int[] { }),
                            new int[] { }));
            Assert("BubbleSort([42]) == [42]  (1 элемент)",
                ArraysEqual(Task3_BubbleSort.BubbleSort(new int[] { 42 }),
                            new int[] { 42 }));

            // ---- Шаг 3: тестируем внешний цикл (3 элемента — 2 прохода внешнего) ----
            Console.WriteLine("\n  [Шаг 3] Внешний цикл, 3 элемента");
            Assert("BubbleSort([3,1,2]) == [1,2,3]",
                ArraysEqual(Task3_BubbleSort.BubbleSort(new int[] { 3, 1, 2 }),
                            new int[] { 1, 2, 3 }));
            Assert("BubbleSort([3,2,1]) == [1,2,3]  (обратный порядок)",
                ArraysEqual(Task3_BubbleSort.BubbleSort(new int[] { 3, 2, 1 }),
                            new int[] { 1, 2, 3 }));

            // ---- Шаг 4: полный набор n=5 ----
            Console.WriteLine("\n  [Шаг 4] Полный цикл, n=5");
            Assert("BubbleSort([5,3,8,1,4]) == [1,3,4,5,8]",
                ArraysEqual(Task3_BubbleSort.BubbleSort(new int[] { 5, 3, 8, 1, 4 }),
                            new int[] { 1, 3, 4, 5, 8 }));

            // Дополнительные тесты
            Console.WriteLine("\n  [Доп.] Одинаковые элементы");
            Assert("BubbleSort([2,2,2]) == [2,2,2]",
                ArraysEqual(Task3_BubbleSort.BubbleSort(new int[] { 2, 2, 2 }),
                            new int[] { 2, 2, 2 }));

            Console.WriteLine("\n  [Доп.] Отрицательные элементы");
            Assert("BubbleSort([-3,-1,-4]) == [-4,-3,-1]",
                ArraysEqual(Task3_BubbleSort.BubbleSort(new int[] { -3, -1, -4 }),
                            new int[] { -4, -3, -1 }));
        }

        // ─────────────────────────────────────────────────────────
        // 2.2  Тесты ColumnSums (вложенные циклы)
        // ─────────────────────────────────────────────────────────
        static void TestColumnSums()
        {
            
            Console.WriteLine("\n╔══════════════════════════════════════════╗");
            Console.WriteLine("║  2.2 — Суммирование матрицы по столбцам  ║");
            Console.WriteLine("╚══════════════════════════════════════════╝");
            Console.WriteLine("  Методика: тесты вложенных циклов (белый ящик)\n");

            // Тест: матрица 1x1 (оба цикла — 1 итерация)
            Console.WriteLine("  [Шаг 1] Матрица 1x1");
            int[,] m1 = { { 5 } };
            Assert("ColumnSums(1x1) == [5]",
                ArraysEqual(Task4_MatrixColumnSum.ColumnSums(m1), new int[] { 5 }));

            // Тест: матрица 1x3 (внешний=1, внутренний=3)
            Console.WriteLine("\n  [Шаг 2] Матрица 1x3 (1 строка, 3 столбца)");
            int[,] m2 = { { 1, 2, 3 } };
            Assert("ColumnSums([[1,2,3]]) == [1,2,3]",
                ArraysEqual(Task4_MatrixColumnSum.ColumnSums(m2), new int[] { 1, 2, 3 }));

            // Тест: матрица 3x1 (внешний=3, внутренний=1)
            Console.WriteLine("\n  [Шаг 3] Матрица 3x1 (3 строки, 1 столбец)");
            int[,] m3 = { { 1 }, { 2 }, { 3 } };
            Assert("ColumnSums([[1],[2],[3]]) == [6]",
                ArraysEqual(Task4_MatrixColumnSum.ColumnSums(m3), new int[] { 6 }));

            // Тест: матрица 3x3 — типовой случай
            Console.WriteLine("\n  [Шаг 4] Матрица 3x3");
            int[,] m4 = {
                { 1, 2, 3 },
                { 4, 5, 6 },
                { 7, 8, 9 }
            };
            Assert("ColumnSums(3x3) == [12, 15, 18]",
                ArraysEqual(Task4_MatrixColumnSum.ColumnSums(m4), new int[] { 12, 15, 18 }));

            // Тест: матрица из нулей
            Console.WriteLine("\n  [Доп.] Матрица из нулей 2x3");
            int[,] m5 = { { 0, 0, 0 }, { 0, 0, 0 } };
            Assert("ColumnSums(zeros 2x3) == [0,0,0]",
                ArraysEqual(Task4_MatrixColumnSum.ColumnSums(m5), new int[] { 0, 0, 0 }));

            // Тест: матрица с отрицательными значениями
            Console.WriteLine("\n  [Доп.] Матрица с отрицательными значениями");
            int[,] m6 = {
                {  1, -2 },
                { -3,  4 }
            };
            Assert("ColumnSums([[1,-2],[-3,4]]) == [-2, 2]",
                ArraysEqual(Task4_MatrixColumnSum.ColumnSums(m6), new int[] { -2, 2 }));

            // Тест: матрица 4x4 (n-1, n, n+1 итераций внешнего цикла)
            Console.WriteLine("\n  [n, n-1, n+1] Матрицы 3x4, 4x4, 5x4");
            int[,] m7 = { { 1,1,1,1 }, { 1,1,1,1 }, { 1,1,1,1 } }; // 3 строки
            Assert("ColumnSums(3x4) == [3,3,3,3]",
                ArraysEqual(Task4_MatrixColumnSum.ColumnSums(m7), new int[] { 3, 3, 3, 3 }));

            int[,] m8 = { { 2,2,2,2 }, { 2,2,2,2 }, { 2,2,2,2 }, { 2,2,2,2 } }; // 4 строки
            Assert("ColumnSums(4x4) == [8,8,8,8]",
                ArraysEqual(Task4_MatrixColumnSum.ColumnSums(m8), new int[] { 8, 8, 8, 8 }));

            int[,] m9 = { { 1,1,1,1 }, { 1,1,1,1 }, { 1,1,1,1 }, { 1,1,1,1 }, { 1,1,1,1 } }; // 5 строк
            Assert("ColumnSums(5x4) == [5,5,5,5]",
                ArraysEqual(Task4_MatrixColumnSum.ColumnSums(m9), new int[] { 5, 5, 5, 5 }));
        }

        //  Main
        static void Main()
        {

            TestSumPositive();
            TestBinarySearch();
            TestBubbleSort();
            TestColumnSums();

            Console.WriteLine("\n══════════════════════════════════════════════════════");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  Итого: пройдено {passed}, провалено {failed}" +
                              $" из {passed + failed} тестов.");
            Console.ResetColor();
            Console.WriteLine("══════════════════════════════════════════════════════");
        }
    }
}
