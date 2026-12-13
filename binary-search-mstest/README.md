# Binary Search MSTest

Набор unit-тестов на MSTest для алгоритма бинарного поиска.

Проверяются граничные позиции, отсутствующие элементы, `null`, отрицательные
числа, несортированный массив, большой массив, количество итераций и перегрузка
метода без параметра `out`.

Запуск из корня репозитория:

```powershell
dotnet test ".\binary-search-mstest\BinarySearchUnitTests\BinarySearchUnitTests.csproj"
```
