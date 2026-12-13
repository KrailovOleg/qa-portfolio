using Microsoft.VisualStudio.TestTools.UnitTesting;
using lab4;
using System;

namespace BinarySearchUnitTests
{
    [TestClass]
    public class BinarySearchUnitTests
    {
        // ГРУППА 1: ГРАНИЧНЫЕ ЗНАЧЕНИЯ И ОДИНОЧНЫЕ ЭЛЕМЕНТЫ

        [TestMethod]
        public void Test01_SingleElementArray_ElementFound()
        {
            int[] M = [10];
            int Key = 10;
            int expectedIndex = 0;
            int expectedIterations = 1;

            int actualIndex = BinarySearch.Search(M, Key, out int actualIterations);

            Assert.AreEqual(expectedIndex, actualIndex, "Тест 01: Один элемент, должен быть найден индекс 0");
            Assert.AreEqual(expectedIterations, actualIterations, "Тест 01: Должна быть 1 итерация");
        }

        [TestMethod]
        public void Test02_SingleElementArray_ElementNotFound()
        {
            int[] M = [10];
            int Key = 5;
            int expectedIndex = -1;

            int actualIndex = BinarySearch.Search(M, Key, out _);

            Assert.AreEqual(expectedIndex, actualIndex, "Тест 02: Элемент отсутствует в массиве из 1 элемента");
        }

        [TestMethod]
        public void Test03_Boundary_FirstElement()
        {
            int[] M = [1, 3, 5, 7, 9];
            int Key = 1;
            int expectedIndex = 0;

            int actualIndex = BinarySearch.Search(M, Key, out _);

            Assert.AreEqual(expectedIndex, actualIndex, "Тест 03: Должен найти первый элемент (индекс 0)");
        }

        [TestMethod]
        public void Test04_Boundary_LastElement()
        {
            int[] M = [1, 3, 5, 7, 9];
            int Key = 9;
            int expectedIndex = 4;

            int actualIndex = BinarySearch.Search(M, Key, out _);

            Assert.AreEqual(expectedIndex, actualIndex, "Тест 04: Должен найти последний элемент (индекс 4)");
        }

        // ГРУППА 2: КЛАССЫ ЭКВИВАЛЕНТНОСТИ (ПОЗИЦИИ В МАССИВЕ)

        [TestMethod]
        public void Test05_CenterElement_OddArray()
        {
            int[] M = [1, 3, 5, 7, 9];
            int Key = 5;
            int expectedIndex = 2;
            int expectedIterations = 1;

            int actualIndex = BinarySearch.Search(M, Key, out int actualIterations);

            Assert.AreEqual(expectedIndex, actualIndex, "Тест 05: Элемент точно в центре нечетного массива");
            Assert.AreEqual(expectedIterations, actualIterations, "Тест 05: Центр должен находиться за 1 итерацию");
        }

        [TestMethod]
        public void Test06_LeftOfCenter_EvenArray()
        {
            int[] M = [2, 4, 6, 8, 10, 12];
            int Key = 4;
            int expectedIndex = 1;

            int actualIndex = BinarySearch.Search(M, Key, out _);

            Assert.AreEqual(expectedIndex, actualIndex, "Тест 06: Поиск элемента в левой половине четного массива");
        }

        [TestMethod]
        public void Test07_RightOfCenter_EvenArray()
        {
            int[] M = [2, 4, 6, 8, 10, 12];
            int Key = 10;
            int expectedIndex = 4;

            int actualIndex = BinarySearch.Search(M, Key, out _);

            Assert.AreEqual(expectedIndex, actualIndex, "Тест 07: Поиск элемента в правой половине четного массива");
        }

        // ГРУППА 3: ОТСУТСТВИЕ ЭЛЕМЕНТА И ВЫХОД ЗА ГРАНИЦЫ

        [TestMethod]
        public void Test08_KeyLessThanMinimum()
        {
            int[] M = [10, 20, 30];
            int Key = 5;

            int actualIndex = BinarySearch.Search(M, Key, out _);

            Assert.AreEqual(-1, actualIndex, "Тест 08: Ключ меньше минимального — возврат -1");
        }

        [TestMethod]
        public void Test09_KeyGreaterThanMaximum()
        {
            int[] M = [10, 20, 30];
            int Key = 50;

            int actualIndex = BinarySearch.Search(M, Key, out _);

            Assert.AreEqual(-1, actualIndex, "Тест 09: Ключ больше максимального — возврат -1");
        }

        [TestMethod]
        public void Test10_ElementAbsentBetweenValues()
        {
            int[] M = [10, 20, 30];
            int Key = 15;

            int actualIndex = BinarySearch.Search(M, Key, out _);

            Assert.AreEqual(-1, actualIndex, "Тест 10: Значение отсутствует между элементами");
        }

        // ГРУППА 4: НАДЕЖНОСТЬ И СПЕЦИАЛЬНЫЕ ДАННЫЕ

        [TestMethod]
        public void Test11_NullArray_Exception()
        {
            Assert.ThrowsException<ArgumentNullException>(
                () => BinarySearch.Search(null!, 5, out _));
        }

        [TestMethod]
        public void Test15_LargeArray_MaxIterations()
        {
            int[] M = new int[255];
            for (int i = 0; i < 255; i++) M[i] = i * 2;
            int Key = 508;
            int expectedIndex = 254;
            int maxExpectedIterations = 8;

            int actualIndex = BinarySearch.Search(M, Key, out int actualIterations);

            Assert.AreEqual(expectedIndex, actualIndex, "Тест 15: Поиск в массиве из 255 элементов");
            Assert.IsTrue(actualIterations <= maxExpectedIterations, $"Тест 15: Итераций не должно быть больше {maxExpectedIterations}");
        }
        [TestMethod]
        public void Test13_UnsortedArray_TriggersSorting()
        {
            int[] M = [5, 1, 9, 3, 7];
            int Key = 9;
            int expectedIndex = 4;

            int actualIndex = BinarySearch.Search(M, Key, out _);

            Assert.AreEqual(expectedIndex, actualIndex, "Тест 13: Несортированный массив должен быть корректно обработан");
        }

        [TestMethod]
        public void Test14_NegativeNumbers()
        {
            int[] M = [-10, -5, 0, 5];
            int Key = -5;
            int expectedIndex = 1;

            int actualIndex = BinarySearch.Search(M, Key, out _);

            Assert.AreEqual(expectedIndex, actualIndex, "Тест 14: Поиск отрицательного числа в отсортированном массиве");
        }

        private static readonly int[] LargeArray = new int[255];

        [TestMethod]
        public void Test16_SearchWithoutIterations_ReturnsCorrectIndex()
        {
            int[] M = [1, 3, 5, 7, 9];
            int Key = 5;
            int expectedIndex = 2;

            int actualIndex = BinarySearch.Search(M, Key);

            Assert.AreEqual(expectedIndex, actualIndex, "Тест 16: перегрузка без out должна возвращать корректный индекс");
        }
    }
}