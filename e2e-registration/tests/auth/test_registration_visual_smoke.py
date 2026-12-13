import logging

from tests.auth.registration_steps import complete_registration_flow

logger = logging.getLogger('e2e.registration.visual')


def test_registration_visual_smoke(
    page,
    base_url,
    unique_email,
    email_otp_getter,
    personal_info_data,
    password_data,
):
    inviter_context = {'has_partner': False, 'inviter_id': None}

    logger.info('[VISUAL] Starting registration smoke test in headed mode')
    logger.info('[VISUAL] Email for this run: %s', unique_email)

    complete_registration_flow(
        page,
        base_url,
        unique_email,
        email_otp_getter,
        inviter_context,
        personal_info_data,
        password_data,
    )

    final_url = page.url
    logger.info('[VISUAL] Final URL after registration: %s', final_url)
    assert '/auth/sign-up/registration-info' in final_url, f'Expected next registration screen, got: {final_url}'

    logger.info('[VISUAL] Smoke test succeeded: user creation flow reached the next registration screen in the browser')
