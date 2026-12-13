import json
import logging
import os
import sys

import pytest
from dotenv import load_dotenv

logging.getLogger('e2e').setLevel(logging.INFO)
load_dotenv(os.path.join(os.path.dirname(__file__), '.env'))

pytest_plugins = ['fixtures.mail']


def pytest_addoption(parser):
    parser.addoption(
        '--inviter-mode',
        action='store',
        default=None,
        choices=['no_partner', 'with_partner'],
        help='Choose whether the user is created without an inviter or with an inviter ID.',
    )
    parser.addoption(
        '--cleanup-created-users',
        action='store_true',
        default=False,
        help='Delete all user accounts recorded by registration tests from the cleanup store.',
    )
    parser.addoption(
        '--reset-created-users',
        action='store_true',
        default=False,
        help='Reset the cleanup store before the next registration session.',
    )


@pytest.fixture(scope='session')
def created_users_store_path():
    return os.path.join(os.path.dirname(__file__), '.created_users.json')


@pytest.fixture(scope='session')
def created_users(created_users_store_path, request):
    path = created_users_store_path
    if request.config.getoption('--reset-created-users') and os.path.exists(path):
        os.remove(path)

    if os.path.exists(path):
        with open(path, 'r', encoding='utf-8') as file:
            try:
                data = json.load(file)
            except json.JSONDecodeError:
                data = []
    else:
        data = []

    if not isinstance(data, list):
        data = []

    yield data

    with open(path, 'w', encoding='utf-8') as file:
        json.dump(data, file, ensure_ascii=False)


@pytest.fixture(scope='session')
def base_url():
    return os.getenv('BASE_URL', 'https://example.com')


@pytest.fixture
def unique_email():
    import random
    import time

    alias_prefix = os.getenv('TEST_EMAIL_ALIAS_PREFIX', 'reg')
    base_email = os.getenv('TEST_EMAIL_BASE') or os.getenv('TEST_EMAIL')
    if base_email:
        if '@' in base_email:
            local, domain = base_email.split('@', 1)
            local = local.split('+', 1)[0]
            alias = f"{local}+{alias_prefix}_{int(time.time())}_{random.randint(100, 999)}@{domain}"
            return alias
        return base_email

    prefix = os.getenv('TEST_EMAIL_PREFIX')
    domain = os.getenv('TEST_EMAIL_DOMAIN')
    if prefix and domain:
        return f"{prefix}+{alias_prefix}_{int(time.time())}_{random.randint(100, 999)}@{domain}"

    return f"testuser+{alias_prefix}_{int(time.time())}_{random.randint(100, 999)}@example.com"


@pytest.fixture
def inviter_context(request):
    mode = request.config.getoption('--inviter-mode')
    if mode == 'no_partner':
        return {'has_partner': False, 'inviter_id': None}
    if mode == 'with_partner':
        return {'has_partner': True, 'inviter_id': 100001}

    if sys.stdin.isatty():
        while True:
            choice = input(
                '\n[REGISTRATION MODE] Кого создавать?\n'
                '1 - пользователь без партнера\n'
                '2 - пользователь с партнером (примерный ID)\n'
                'Введите 1 или 2: '
            ).strip().lower()

            if choice in {'1', 'no', 'нет', 'n'}:
                return {'has_partner': False, 'inviter_id': None}
            if choice in {'2', 'yes', 'да', 'y'}:
                return {'has_partner': True, 'inviter_id': 100001}

            print('Некорректный ввод. Введите 1 или 2.')

    return {'has_partner': False, 'inviter_id': None}


@pytest.fixture
def personal_info_data():
    return {
        'first_name': 'E2E',
        'last_name': 'Регистрация',
        'country': 'Кыргызстан',
    }


@pytest.fixture
def password_data():
    return {
        'password': os.getenv('TEST_USER_PASSWORD', 'ExamplePass123!'),
        'confirm_password': os.getenv('TEST_USER_PASSWORD', 'ExamplePass123!'),
    }
