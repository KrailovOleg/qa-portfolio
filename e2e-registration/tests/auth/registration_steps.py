import logging
import os

import pytest

from pages.auth.registration_page import RegistrationPage
from utils.env_file import update_env_file

logger = logging.getLogger('e2e.registration')


def log_step(step_name, message=None):
    if message:
        logger.info('[STEP %s] %s', step_name, message)
    else:
        logger.info('[STEP %s]', step_name)


def step_open_registration(registration_page, base_url):
    log_step('1', 'Open registration page')
    registration_page.open(f"{base_url}/auth/sign-up")


def step_register_email(registration_page, unique_email):
    log_step('2', 'Select email registration and fill email')
    registration_page.select_email_registration()
    registration_page.fill_email(unique_email)
    registration_page.submit_registration()


def step_confirm_email_otp(registration_page, unique_email, email_otp_getter):
    log_step('3', 'Wait for OTP modal to appear')
    assert registration_page.wait_for_otp_modal(), 'OTP modal was not detected after submit'

    try:
        log_step('4', 'Read OTP code from mailbox')
        otp_code = email_otp_getter(unique_email)
    except RuntimeError:
        logger.warning('IMAP credentials are not configured; skipping OTP auto-complete')
        pytest.skip('IMAP credentials not set; skipping OTP auto-complete')
    except TimeoutError as exc:
        logger.error('OTP was not received: %s', exc)
        pytest.fail(f'OTP not received within timeout: {exc}')

    logger.info('[STEP 5] Fill PIN code received from email: %s', otp_code)
    registration_page.fill_otp(otp_code)
    registration_page.confirm_otp()
    registration_page.wait_for_post_otp_state()


def step_fill_personal_info(registration_page, inviter_context, personal_info_data):
    log_step('6', 'Verify personal info form after OTP confirmation')
    assert registration_page.wait_for_personal_info_form(), 'Personal info form was not shown after OTP confirmation'

    if inviter_context['has_partner']:
        invite_message = 'partner ID configured for this test'
    else:
        invite_message = 'no partner'
    logger.info('[STEP 6A] Invite mode: %s', invite_message)

    registration_page.fill_personal_info(
        inviter_id=inviter_context['inviter_id'],
        no_partner=not inviter_context['has_partner'],
        first_name=personal_info_data['first_name'],
        last_name=personal_info_data['last_name'],
        country=personal_info_data['country'],
    )
    registration_page.submit_personal_info()

    if not registration_page.wait_for_password_form():
        pytest.fail(
            'Registration stopped on the personal-info step: the page did not advance to the password form. '
            'The registration form rejected the data at this stage and the flow cannot continue.'
        )


def step_fill_password(registration_page, password_data):
    log_step('7', 'Verify password form after personal info submission')
    if not registration_page.wait_for_password_form():
        pytest.fail(
            'Registration failed before password step: the password form never appeared after personal-info submit. '
            'The app stayed on the previous screen and validation did not pass.'
        )

    values = list(password_data.values())
    registration_page.fill_password_form(
        values[0],
        confirm_password=values[1] if len(values) > 1 else values[0],
    )

    events = registration_page.submit_password_form()
    assert events, 'No network events were captured after final registration click'

    personal_requests = [
        event for event in events
        if event.get('kind') == 'request' and 'identity/users/personal' in event.get('url', '')
    ]
    assert personal_requests, 'Final personal registration endpoint was not called after password submit'

    personal_responses = [
        event for event in events
        if event.get('kind') == 'response' and 'identity/users/personal' in event.get('url', '') and event.get('status') in {200, 201, 202, 204}
    ]
    assert personal_responses, 'Final personal registration endpoint did not return success status'

    body = personal_responses[0].get('body') or {}
    user_name = body.get('userName')
    if not user_name:
        pytest.fail('Final personal registration response did not include userName, so no account credentials could be stored for delete tests.')

    env_path = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(__file__))), '.env')
    update_env_file(env_path, 'DELETE_USER_NAME', user_name)
    update_env_file(env_path, 'DELETE_USER_PASSWORD', values[0])
    logger.info('[STEP 7A] Final personal registration request hit %s with status %s', personal_responses[0]['url'], personal_responses[0]['status'])
    logger.info('[STEP 7B] Saved generated credentials for cleanup.')


def complete_registration_flow(page, base_url, unique_email, email_otp_getter, inviter_context, personal_info_data, password_data):
    registration_page = RegistrationPage(page)
    step_open_registration(registration_page, base_url)
    step_register_email(registration_page, unique_email)
    step_confirm_email_otp(registration_page, unique_email, email_otp_getter)
    step_fill_personal_info(registration_page, inviter_context, personal_info_data)
    step_fill_password(registration_page, password_data)
    logger.info('[STEP 8] Final state after password submission: %s', page.url)
    return page
