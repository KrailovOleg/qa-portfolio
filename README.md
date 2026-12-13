# QA Portfolio

Портфолио по автоматизации тестирования.
В репозитории собраны unit- и end-to-end-тесты на C# и Python, а также
Playwright-проект на TypeScript с запуском проверок в GitHub Actions.

## Проекты

| Папка | Тип проверок | Технологии | Что проверяется |
| --- | --- | --- | --- |
| [`algorithm-tests/`](algorithm-tests/) | Автоматизированные проверки с консольным runner | C#, .NET 8 | Сумма положительных элементов, бинарный поиск, пузырьковая сортировка, суммы столбцов матрицы |
| [`fibonacci-project/`](fibonacci-project/) | Приложение и unit-тесты | C#, .NET 9, xUnit | Расчёт чисел Фибоначчи и валидация пользовательского ввода |
| [`quadratic-equation-tests/`](quadratic-equation-tests/) | Unit-тесты | C#, .NET 9, xUnit | Дискриминант, корни квадратного уравнения, граничные и дробные значения |
| [`binary-search-mstest/`](binary-search-mstest/) | Unit-тесты | C#, .NET 8, MSTest | Бинарный поиск, границы массива, ошибки, итерации и специальные данные |
| [`autotest/`](autotest/) | E2E UI smoke-тест | Python, Playwright | Авторизация, каталог, сортировка, корзина и оформление заказа в Sauce Demo |
| [`e2e-registration/`](e2e-registration/) | E2E UI/API-тесты | Python, pytest, Playwright, IMAP | Регистрация пользователя, OTP из почты, варианты с партнёром и удаление тестовых аккаунтов |
| [`playwright-typescript/`](playwright-typescript/) | E2E UI-тесты и CI | TypeScript, Playwright, GitHub Actions | Проверка документации Playwright в Chromium, Firefox и WebKit |

## Быстрый запуск

### Проверки алгоритмов

Требуется .NET SDK 8.0. Проект запускается из корня репозитория:

```powershell
dotnet run --project ".\algorithm-tests\algorithm runner.csproj"
```

### Unit-тесты Fibonacci

Требуется .NET SDK 9.0:

```powershell
dotnet test ".\fibonacci-project\FibonacciTests\FibonacciTests\FibonacciTests.csproj"
```

Запуск консольного приложения:

```powershell
dotnet run --project ".\fibonacci-project\FibonacciApp\FibonacciApp\FibonacciApp.csproj"
```

### Дополнительные unit-тесты

```powershell
dotnet test ".\quadratic-equation-tests\EquationCalculator.Tests\EquationCalculator.Tests\EquationCalculator.Tests.csproj"
dotnet test ".\binary-search-mstest\BinarySearchUnitTests\BinarySearchUnitTests.csproj"
```

### E2E smoke-тест Sauce Demo

Требуются Python 3.10+ и браузер Chromium для Playwright:

```powershell
python -m venv .venv
.\.venv\Scripts\Activate.ps1
python -m pip install playwright
playwright install chromium
python ".\autotest\tests.py"
```

Тест использует публичный демо-сайт `https://www.saucedemo.com` и запускает
браузер в видимом режиме.

### Playwright на TypeScript

Требуется Node.js 20+:

```powershell
cd .\playwright-typescript
npm ci
npx playwright install
npm test
```

Для проекта настроен GitHub Actions workflow, который запускает тесты в CI на
Chromium, Firefox и WebKit и сохраняет HTML-отчёт.

### E2E-регистрация

```powershell
cd .\e2e-registration
python -m venv .venv
.\.venv\Scripts\Activate.ps1
python -m pip install -r requirements.txt
playwright install chromium
Copy-Item .env.example .env
pytest
```

Перед запуском необходимо заполнить `.env` параметрами разрешённого тестового
стенда: `BASE_URL`, `API_BASE_URL`, `TEST_EMAIL_BASE`, IMAP-доступом и
`TEST_USER_PASSWORD`. Значение `example.com` является заглушкой.

Полезные варианты запуска:

```powershell
pytest --inviter-mode no_partner
pytest --inviter-mode with_partner
pytest -m smoke
```

Подробное описание переменных окружения и сценариев находится в
[`e2e-registration/README.md`](e2e-registration/README.md).

## Условия запуска

Для E2E-сценариев требуется доступ к соответствующему тестовому стенду.
Сценарии регистрации используют тестовый почтовый ящик для получения OTP, а
сценарии удаления аккаунтов рассчитаны только на тестовые данные.
