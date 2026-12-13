import logging

from tests.auth.registration_steps import complete_registration_flow

logger = logging.getLogger('e2e.registration.next_screen')


def test_registration_next_screen_after_submit(
    page,
    base_url,
    unique_email,
    email_otp_getter,
    personal_info_data,
    password_data,
):
    inviter_context = {'has_partner': True, 'inviter_id': 100001}
    complete_registration_flow(
        page,
        base_url,
        unique_email,
        email_otp_getter,
        inviter_context,
        personal_info_data,
        password_data,
    )

    body_text = page.locator('body').inner_text()
    assert '/auth/sign-up/registration-info' in page.url, f'Expected registration info page, got: {page.url}'
    assert body_text.strip(), 'Next screen body is empty after registration submit'
    logger.info('[RESULT] Post-registration screen is visible and non-empty')
