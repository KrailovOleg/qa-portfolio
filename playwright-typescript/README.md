# Playwright TypeScript

E2E-проект на TypeScript и Playwright.
Тесты проверяют заголовок сайта и переход к разделу Installation.

Playwright настроен для Chromium, Firefox и WebKit. В `.github/workflows/`
добавлен GitHub Actions workflow с установкой зависимостей, браузеров, запуском
тестов и публикацией HTML-отчёта.

## Запуск

```powershell
npm ci
npx playwright install
npm test
```
