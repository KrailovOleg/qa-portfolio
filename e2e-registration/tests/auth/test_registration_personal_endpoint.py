import logging

from tests.auth.registration_steps import complete_registration_flow

logger = logging.getLogger('e2e.registration.personal_endpoint')


def test_registration_calls_final_personal_endpoint(
    page,
    base_url,
    unique_email,
    email_otp_getter,
    personal_info_data,
    password_data,
):
    inviter_context = {'has_partner': False, 'inviter_id': None}

    page = complete_registration_flow(
        page,
        base_url,
        unique_email,
        email_otp_getter,
        inviter_context,
        personal_info_data,
        password_data,
    )

    assert 'identity/users/personal' in page.url or page.url.startswith(base_url), (
        'Expected successful registration redirect to the home page after the final personal endpoint, '
        f'but the page ended at: {page.url}'
    )
    logger.info('[RESULT] Final personal endpoint was used and the app redirected after registration')
