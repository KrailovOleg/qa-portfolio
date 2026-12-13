import json
import logging
import os
import pytest

from pages.auth.registration_page import RegistrationPage

logger = logging.getLogger('e2e.delete-account')


def delete_account_by_user_name(page, user_name, password):
    response = page.request.delete(
        f"{os.getenv('API_BASE_URL', 'https://example.com')}/v1/api/identity/users/account",
        headers={'Content-Type': 'application/json'},
        data=json.dumps({'userName': str(user_name), 'password': password}),
    )

    assert response.ok, f'Unexpected delete response: status={response.status}, body={response.text()}'
    payload = response.json()
    assert payload.get('status') == 'SUCCESS', f'Delete request failed: {payload}'
    assert payload.get('errorDetails') in (None, ''), f'Delete request returned error details: {payload}'
    logger.info('[DELETE] Deleted userName=%s successfully', user_name)
    return payload


def delete_accounts_by_credentials(page, user_credentials):
    results = []
    for user_name, password in user_credentials:
        results.append(delete_account_by_user_name(page, user_name, password))
    return results


@pytest.fixture
def delete_user_credentials():
    user_name = os.getenv('DELETE_USER_NAME')
    password = os.getenv('DELETE_USER_PASSWORD')
    if not user_name or not password:
        pytest.fail(
            'Direct delete test is not configured: set DELETE_USER_NAME and DELETE_USER_PASSWORD in the environment '
            'before running the delete smoke tests.'
        )
    return str(user_name), str(password)


@pytest.mark.smoke
def test_delete_account_smoke(page, delete_user_credentials):
    user_name, password = delete_user_credentials
    payload = delete_account_by_user_name(page, user_name, password)
    assert payload['status'] == 'SUCCESS', payload
    logger.info('[RESULT] Smoke delete account test passed for userName=%s', user_name)


def test_delete_created_accounts(page, created_users):
    if not created_users:
        pytest.fail(
            'No created test users were recorded in the cleanup store. Create a user first or populate the cleanup store '
            'before running the bulk delete test.'
        )

    user_count = len(created_users)
    for user_name, password in list(created_users):
        delete_account_by_user_name(page, user_name, password)

    created_users.clear()
    logger.info('[RESULT] Deleted %s created test users from the cleanup store', user_count)
# Регистрация выполняется в наборе тестов авторизации; удаление затрагивает только
#известных пользователей, указанных через переменные окружения или хранилище очистки
