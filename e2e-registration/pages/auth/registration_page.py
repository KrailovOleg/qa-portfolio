import os
import time

import pytest


class RegistrationPage:
    EMAIL_TAB_CANDIDATES = [
        'text=E-mail',
        'text=Email',
        'text=Электронная',
        'text=Почта',
        'text=почта',
        'text=По e-mail',
        'text=По e‑mail',
    ]
    EMAIL_INPUT_SELECTORS = [
        'input[type="email"]',
        'input[name="email"]',
        'input[placeholder*="@"]',
        'input[placeholder*="Email"]',
        'input[placeholder*="E-mail"]',
    ]
    PIN_INPUT_SELECTOR = 'input[aria-label="Please enter your pin code"]'
    PERSONAL_INFO_TEXT = 'Личная информация'

    def __init__(self, page):
        self.page = page

    def open(self, url):
        self.page.goto(url)

    def select_email_registration(self):
        for selector in self.EMAIL_TAB_CANDIDATES:
            try:
                locator = self.page.locator(selector)
                if locator.count() > 0:
                    locator.first.click()
                    return True
            except Exception:
                continue

        buttons = self.page.locator('button')
        if buttons.count() >= 2:
            try:
                buttons.nth(1).click(timeout=3000)
                return True
            except Exception:
                pass
        return False

    def fill_email(self, email):
        for selector in self.EMAIL_INPUT_SELECTORS:
            try:
                locator = self.page.locator(selector)
                if locator.count() > 0:
                    locator.first.fill(email)
                    return
            except Exception:
                continue
        pytest.fail('Email input was not found on registration page')

    def submit_registration(self):
        for selector in ['button[type="submit"]', 'button:has-text("Отправить")', 'button:has-text("Send")']:
            try:
                locator = self.page.locator(selector)
                if locator.count() > 0:
                    locator.first.click(timeout=5000)
                    return
            except Exception:
                continue

        buttons = self.page.locator('button')
        if buttons.count() > 0:
            buttons.last.click(timeout=5000)

    def wait_for_otp_modal(self):
        self.page.wait_for_timeout(5000)
        return self.page.locator(self.PIN_INPUT_SELECTOR).count() > 0

    def fill_otp(self, code):
        pins = self.page.locator(self.PIN_INPUT_SELECTOR)
        if pins.count() == 0:
            pytest.fail('OTP pin inputs were not found')

        digits = [ch for ch in str(code) if ch.isdigit()]
        for index, ch in enumerate(digits[:pins.count()]):
            pins.nth(index).fill(ch)

    def confirm_otp(self):
        for text in ['Подтвердить', 'Verify', 'Confirm', 'Continue']:
            try:
                locator = self.page.locator(f'button:has-text("{text}")')
                if locator.count() > 0:
                    locator.first.click()
                    return
            except Exception:
                continue

    def wait_for_post_otp_state(self):
        self.page.wait_for_load_state('networkidle')

    def wait_for_personal_info_form(self):
        self.page.wait_for_timeout(2000)
        return self.page.locator(f'text={self.PERSONAL_INFO_TEXT}').count() > 0

    def fill_personal_info(self, inviter_id=None, no_partner=True, first_name='Тест', last_name='Пользователь', country='Кыргызстан'):
        def set_field_value(index, value):
            self.page.locator('input').nth(index).evaluate(
                "(element, newValue) => {\n"
                "  element.focus();\n"
                "  const nativeInputValueSetter = Object.getOwnPropertyDescriptor(window.HTMLInputElement.prototype, 'value').set;\n"
                "  nativeInputValueSetter.call(element, newValue);\n"
                "  element.dispatchEvent(new Event('input', { bubbles: true }));\n"
                "  element.dispatchEvent(new Event('change', { bubbles: true }));\n"
                "}",
                value,
            )

        if no_partner:
            checkbox = self.page.locator('input[type="checkbox"]').first
            if checkbox.count() > 0:
                checkbox.check(force=True)

        if inviter_id is not None:
            inviter_fields = self.page.locator('input:not([type="checkbox"])')
            if inviter_fields.count() > 0:
                set_field_value(0, str(inviter_id))

        if self.page.locator('input').count() >= 5:
            set_field_value(2, last_name)
            set_field_value(3, first_name)

            country_field = self.page.locator('input').nth(4)
            if country_field.count() > 0:
                try:
                    country_field.click(timeout=3000)
                except Exception:
                    pass
                self.page.wait_for_timeout(1000)

                option_selectors = [
                    self.page.locator('[role="option"]'),
                    self.page.locator('div[id*="option"]'),
                ]
                for options in option_selectors:
                    if options.count() == 0:
                        continue
                    for index in range(options.count()):
                        option_text = options.nth(index).inner_text().strip()
                        if country.lower() in option_text.lower():
                            options.nth(index).click(force=True, timeout=5000)
                            return

                try:
                    country_field.fill(country)
                except Exception:
                    pass
                self.page.wait_for_timeout(500)
                for options in option_selectors:
                    if options.count() == 0:
                        continue
                    for index in range(options.count()):
                        option_text = options.nth(index).inner_text().strip()
                        if country.lower() in option_text.lower():
                            options.nth(index).click(force=True, timeout=5000)
                            return

                self.page.keyboard.press('ArrowDown')
                self.page.keyboard.press('Enter')
                return

        last_name_selectors = [
            'input[placeholder*="фам"]',
            'input[name*="last" i]',
            'input[name*="surname" i]',
            'input[placeholder*="Фам"]',
        ]
        for selector in last_name_selectors:
            last_name_input = self.page.locator(selector)
            if last_name_input.count() > 0:
                last_name_input.first.fill(last_name)
                break

        first_name_selectors = [
            'input[placeholder*="имя"]',
            'input[name*="first" i]',
            'input[placeholder*="Имя"]',
        ]
        for selector in first_name_selectors:
            first_name_input = self.page.locator(selector)
            if first_name_input.count() > 0:
                first_name_input.first.fill(first_name)
                break

        country_field = self.page.locator('input[role="combobox"], input[aria-autocomplete="list"], input[placeholder*="Страна"], input[placeholder*="country" i]').first
        if country_field.count() > 0:
            try:
                country_field.click(timeout=3000)
            except Exception:
                pass
            try:
                country_field.fill(country)
            except Exception:
                pass
            self.page.wait_for_timeout(500)

    def submit_personal_info(self):
        button_candidates = [
            'button:has-text("Продолжить")',
            'button:has-text("Далее")',
            'button:has-text("Continue")',
            'button:has-text("Next")',
            'button:has-text("Submit")',
            'button[type="submit"]',
        ]
        for selector in button_candidates:
            button = self.page.locator(selector)
            if button.count() > 0:
                button.first.click(timeout=10000)
                self.page.wait_for_timeout(3000)
                try:
                    self.page.wait_for_load_state('networkidle', timeout=15000)
                except Exception:
                    pass
                return

    def wait_for_password_form(self):
        deadline = time.time() + 30
        while time.time() < deadline:
            candidates = [
                'text=Создание пароля',
                'text=Create password',
                'text=Password',
                'input[placeholder="Введите пароль"]',
                'input[placeholder="Password"]',
                'input[placeholder="Повторите введенный пароль"]',
                'input[type="password"]',
                'button:has-text("Зарегистрироваться")',
                'button:has-text("Register")',
            ]
            for selector in candidates:
                if self.page.locator(selector).count() > 0:
                    return True
            self.page.wait_for_timeout(500)
        return False

    def fill_password_form(self, password=None, confirm_password=None, agree_terms=True):
        password = password or os.getenv('TEST_USER_PASSWORD', 'ExamplePass123!')
        if confirm_password is None:
            confirm_password = password

        selectors = [
            'input[placeholder="Введите пароль"]',
            'input[placeholder="Password"]',
            'input[type="password"]',
        ]
        for selector in selectors:
            pwd = self.page.locator(selector)
            if pwd.count() > 0:
                pwd.first.fill(password)
                break

        selectors = [
            'input[placeholder="Повторите введенный пароль"]',
            'input[placeholder="Confirm password"]',
            'input[type="password"]',
        ]
        for selector in selectors:
            confirm = self.page.locator(selector)
            if confirm.count() > 1:
                confirm.nth(1).fill(confirm_password)
                break
            if confirm.count() > 0:
                confirm.first.fill(confirm_password)
                break

        if agree_terms:
            checkbox = self.page.locator('input[type="checkbox"]')
            if checkbox.count() > 0:
                checkbox.first.check(force=True)
                return

            terms_candidates = [
                'label:has-text("Подтверждаю согласие")',
                'label:has-text("Согласие")',
                'label:has-text("I agree")',
            ]
            for selector in terms_candidates:
                checkbox = self.page.locator(selector)
                if checkbox.count() > 0:
                    checkbox.first.click(force=True)
                    break

    def submit_password_form(self):
        register_btn = self.page.locator('button:has-text("Зарегистрироваться")')
        if register_btn.count() > 0:
            return self._capture_registration_events(lambda: register_btn.first.click(timeout=10000))

        register_btn = self.page.locator('button:has-text("Register")')
        if register_btn.count() > 0:
            return self._capture_registration_events(lambda: register_btn.first.click(timeout=10000))

        submit_btn = self.page.locator('button[type="submit"]')
        if submit_btn.count() > 0:
            return self._capture_registration_events(lambda: submit_btn.first.click(timeout=10000))

        pytest.fail('Final registration button was not found')

    def _capture_registration_events(self, click_action):
        events = []

        def on_request(request):
            events.append({'kind': 'request', 'method': request.method, 'url': request.url})

        def on_response(response):
            body = None
            try:
                if 'json' in (response.headers.get('content-type', '') or '').lower():
                    body = response.json()
            except Exception:
                body = None
            events.append({
                'kind': 'response',
                'status': response.status,
                'method': response.request.method,
                'url': response.url,
                'body': body,
            })

        self.page.on('request', on_request)
        self.page.on('response', on_response)
        try:
            click_action()
            self.page.wait_for_timeout(8000)
            return events
        finally:
            self.page.remove_listener('request', on_request)
            self.page.remove_listener('response', on_response)
