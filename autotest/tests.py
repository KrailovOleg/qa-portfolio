from playwright.sync_api import sync_playwright

PASS = "\033[92m✓\033[0m"
FAIL = "\033[91m✗\033[0m"

passed = 0
failed = 0

def check(name: str, condition: bool):
    global passed, failed
    if condition:
        print(f"  {PASS} {name}")
        passed += 1
    else:
        print(f"  {FAIL} {name}")
        failed += 1

with sync_playwright() as p:
    browser = p.chromium.launch(headless=False)
    context = browser.new_context()
    page = context.new_page()

    BASE_URL = "https://www.saucedemo.com"

    # ─────────────────────────────────────────────
    # 1. ГЛУБОКАЯ ПРОВЕРКА АВТОРИЗАЦИИ
    # ─────────────────────────────────────────────
    print("\n🔐 Блок 1: Авторизация и Безопасность")
    page.goto(BASE_URL)

    # Тест 1: Пустые поля
    page.click("#login-button")
    check("Ошибка при пустых полях", "Username is required" in page.locator("[data-test='error']").inner_text())

    # Тест 2: Неверный пароль
    page.fill("#user-name", "standard_user")
    page.fill("#password", "wrong_sauce")
    page.click("#login-button")
    check("Ошибка при неверном пароле", "Username and password do not match" in page.locator("[data-test='error']").inner_text())

    # Тест 3: Успешный вход
    page.fill("#password", "secret_sauce")
    page.click("#login-button")
    check("Вход в систему выполнен", "inventory.html" in page.url)

    # ─────────────────────────────────────────────
    # 2. ИНТЕРФЕЙС КАТАЛОГА
    # ─────────────────────────────────────────────
    print("\n🛒 Блок 2: Интерфейс каталога")
    check("Заголовок 'Products' на месте", page.is_visible(".title"))
    check("Иконка корзины отображается", page.is_visible(".shopping_cart_link"))
    
    items = page.locator(".inventory_item")
    check("Все 6 товаров загружены", items.count() == 6)

    # ─────────────────────────────────────────────
    # 3. УМНАЯ СОРТИРОВКА
    # ─────────────────────────────────────────────
    print("\n📶 Блок 3: Валидация сортировки")
    
    # Тест: От дорогого к дешевому (High to Low)
    page.select_option(".product_sort_container", "hilo")
    price_texts = page.locator(".inventory_item_price").all_inner_texts()
    prices = [float(p.replace('$', '')) for p in price_texts]
    check("Сортировка (Price High to Low) работает", prices == sorted(prices, reverse=True))

    # ─────────────────────────────────────────────
    # 4. РАБОТА С КОРЗИНОЙ
    # ─────────────────────────────────────────────
    print("\n🛍️ Блок 4: Логика корзины")
    
    btn = page.locator(".inventory_item button").first
    item_name_before = page.locator(".inventory_item_name").first.inner_text()
    
    btn.click()
    check("Кнопка сменила текст на 'Remove'", btn.inner_text() == "Remove")
    check("Счетчик корзины стал '1'", page.inner_text(".shopping_cart_badge") == "1")

    page.click(".shopping_cart_link")
    check("Переход в корзину успешен", "cart.html" in page.url)
    check("В корзине именно тот товар, что мы добавили", page.inner_text(".inventory_item_name") == item_name_before)

    # ─────────────────────────────────────────────
    # 5. ОФОРМЛЕНИЕ ЗАКАЗА
    # ─────────────────────────────────────────────
    print("\n💳 Блок 5: Оформление заказа")
    
    page.click("#checkout")
    check("Доступ к странице данных покупателя", "checkout-step-one" in page.url)

    page.fill("#first-name", "Test")
    page.fill("#last-name", "User")
    page.fill("#postal-code", "0000")
    page.click("#continue")
    check("Доступ к странице подтверждения (Overview)", "checkout-step-two" in page.url)

    # Проверка расчета
    subtotal = page.locator(".summary_subtotal_label").inner_text()
    check("Цена товара в чеке совпадает", str(prices[0]) in subtotal)

    page.click("#finish")
    check("Заказ завершен (экран Success)", "checkout-complete" in page.url)
    check("Виден заголовок завершения", page.is_visible(".complete-header"))

    # ─────────────────────────────────────────────
    # 6. ВЫХОД И БЕЗОПАСНОСТЬ СЕССИИ
    # ─────────────────────────────────────────────
    print("\n🚪 Блок 6: Завершение сессии")
    
    page.click("#react-burger-menu-btn")
    # Ожидаем пока меню станет видимым (
    page.wait_for_selector("#logout_sidebar_link", state="visible")
    page.click("#logout_sidebar_link")
    
    check("Вернулись на форму логина", page.is_visible("#login-button"))
    
    # Попытка зайти на страницу инвентаря без логина
    page.goto("https://www.saucedemo.com/inventory.html")
    check("Защита: нельзя зайти в каталог без авторизации", "Epic sadface" in page.locator("[data-test='error']").inner_text())

    # ─────────────────────────────────────────────
    # ИТОГ
    # ─────────────────────────────────────────────
    browser.close()

    total = passed + failed
    print(f"\n{'═' * 45}")
    print(f"  ИТОГ: {total} проверок | {PASS} {passed} ПРОШЛО | {FAIL} {failed} ПРОВАЛЕНО")
    print(f"{'═' * 45}\n")