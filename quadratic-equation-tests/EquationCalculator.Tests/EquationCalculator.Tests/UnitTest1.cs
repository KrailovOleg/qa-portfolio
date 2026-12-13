using Xunit;
using EquationCalculator;
using System.Collections.Generic;
using System;
using System.Linq;

namespace EquationCalculator.Tests
{
    public class SolverTests
    {
        // Тесты 1, 2, 6, 7
        [Theory]
        [InlineData(2, -5, 2, 9, 0.5, 2.0)]     // 2 корня
        [InlineData(3, 6, 3, 0, -1.0)]          // 1 корень (передаем только один ожидаемый корень)
        [InlineData(-3, 9, -6, 9, 1.0, 2.0)]    // Отрицательное a
        [InlineData(5, 0, -20, 400, -2.0, 2.0)] // b = 0
        public void Test_NormalEquations(double a, double b, double c, double expD, params double[] expectedRoots)
        {
            var result = EquationSolver.Calculate(a, b, c);

            Assert.Equal(expD, result.D);
            Assert.NotNull(result.Roots);

            // Сортируем фактические корни, чтобы порядок всегда совпадал с ожидаемым
            var actualRoots = result.Roots.OrderBy(r => r).ToArray();

            // Динамически создаем инспекторы для каждого ожидаемого корня
            var inspectors = expectedRoots
                .OrderBy(r => r)
                .Select(expected => new Action<double>(actual => Assert.Equal(expected, actual, precision: 1)))
                .ToArray();

            Assert.Collection(actualRoots, inspectors);
           
        }

        // Тесты 3 и 9: Случаи, когда корней нет
        [Theory]
        [InlineData(-2, 4, -3, -8)]
        [InlineData(6.2, 5, 7, -148.6)]
        public void Test_NegativeDiscriminant(double a, double b, double c, double expD)
        {
            var result = EquationSolver.Calculate(a, b, c);

            Assert.Equal(expD, result.D ?? 0, 1);
            Assert.NotNull(result.Roots);
            Assert.Empty(result.Roots);
        }

        // Тест 4: Валидация a = 0
        [Fact]
        public void Test_ZeroA_ErrorMessage()
        {
            var result = EquationSolver.Calculate(0, 5, -10);

            Assert.Equal("a не может быть 0", result.ErrorMessage);
            Assert.Null(result.Roots);
        }

        // Тест 5: Граничные значения
        [Fact]
        public void Test_BoundaryValues()
        {
            var result = EquationSolver.Calculate(1001, 22, 33);

            Assert.Contains("1000", result.ErrorMessage);
            Assert.Null(result.Roots);
        }

        // Тест 8: Дробные числа
        [Fact]
        public void Test_FractionalValues_WithCollection()
        {
            var result = EquationSolver.Calculate(-2.2, -4, 2);

            Assert.Equal(33.6, result.D ?? 0, precision: 1);
            Assert.NotNull(result.Roots);

            // Сортируем
            var sortedRoots = result.Roots.OrderBy(r => r).ToArray();
            Assert.Collection(sortedRoots,
                root1 => Assert.Equal(-2.19, root1, precision: 2),
                root2 => Assert.Equal(0.37, root2, precision: 2)
            );
        }
    }
}