import logging

from tests.auth.registration_steps import complete_registration_flow

logger = logging.getLogger('e2e.registration.no_partner')


def test_registration_email_flow_without_partner(
    page,
    base_url,
    unique_email,
    email_otp_getter,
    personal_info_data,
    password_data,
):
    inviter_context = {'has_partner': False, 'inviter_id': None}
    complete_registration_flow(
        page,
        base_url,
        unique_email,
        email_otp_getter,
        inviter_context,
        personal_info_data,
        password_data,
    )
    assert page.url.startswith(f'{base_url}/'), f'Expected successful redirect after registration, got: {page.url}'
    logger.info('[RESULT] No-partner registration flow completed and redirected to the app root successfully')
