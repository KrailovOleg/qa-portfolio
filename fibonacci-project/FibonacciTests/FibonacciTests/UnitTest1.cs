using System;
using Xunit;
using FibonacciApp;

namespace FibonacciTests
{
    public class FibonacciAppTests
    {
        // --- Положительные тесты (проверка корректности алгоритма Фибоначчи) ---

        // Проверяет, что при n = 0 программа возвращает 0
        [Fact]
        public void Test_Algorithm_0() => Assert.Equal(0, Program.CalculateFibonacci(0));

        // Проверяет, что при n = 1 программа возвращает 1
        [Fact]
        public void Test_Algorithm_1() => Assert.Equal(1, Program.CalculateFibonacci(1));

        // Проверяет корректность вычисления для обычного значения
        [Fact]
        public void Test_Algorithm_10() => Assert.Equal(55, Program.CalculateFibonacci(10));

        // Проверяет работу алгоритма на максимально допустимом значении
        [Fact]
        public void Test_Algorithm_46() => Assert.Equal(1836311903, Program.CalculateFibonacci(46));


        // --- Негативные тесты (проверка обработки ошибок ввода) ---

        // Проверяет реакцию программы на пустой ввод
        [Fact]
        public void Test_EmptyInput()
        {
            var ex = Assert.Throws<Exception>(() => Program.ValidateAndParseInput(""));
            Assert.Equal("это не число.", ex.Message);
        }

        // Проверяет ситуацию, когда пользователь вводит два числа вместо одного
        [Fact]
        public void Test_TwoNumbers()
        {
            // Ловим исключение и проверяем текст ошибки
            var exception = Record.Exception(() => Program.ValidateAndParseInput("1 2"));

            Assert.NotNull(exception);
            Assert.Equal("введите 1 число.", exception.Message);
        }

        // Проверяет ввод дробного числа
        [Fact]
        public void Test_DecimalInput()
        {
            var ex = Assert.Throws<Exception>(() => Program.ValidateAndParseInput("5,5"));
            Assert.Equal("требуется целое число.", ex.Message);
        }

        // Проверяет ввод строки, которая не является числом
        [Fact]
        public void Test_NotANumber()
        {
            var ex = Assert.Throws<Exception>(() => Program.ValidateAndParseInput("привет"));
            Assert.Equal("это не число.", ex.Message);
        }

        // Проверяет ввод отрицательного числа
        [Fact]
        public void Test_NegativeInput()
        {
            var ex = Assert.Throws<Exception>(() => Program.ValidateAndParseInput("-1"));
            Assert.Equal("номер не может быть отрицательным.", ex.Message);
        }

        // Значение 47 выходит за пределы типа int для чисел Фибоначчи
        [Fact]
        public void Test_BigInput()
        {
            var ex = Assert.Throws<Exception>(() => Program.ValidateAndParseInput("47"));
            Assert.Equal("слишком большое значение.", ex.Message);
        }
    }
}