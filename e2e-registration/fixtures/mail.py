import logging
import os
import re
import time

import pytest

from utils.mail_helper import extract_otp_from_body

logger = logging.getLogger('e2e.mail')


@pytest.fixture
def email_otp_getter():
    """Poll IMAP mailbox and return the OTP code found in an email body."""
    imap_host = os.getenv('IMAP_HOST')
    imap_user = os.getenv('IMAP_USER')
    imap_pass = os.getenv('IMAP_PASS')
    imap_port = int(os.getenv('IMAP_PORT', '993'))
    imap_ssl = os.getenv('IMAP_SSL', '1') not in ('0', 'false', 'False')
    imap_folder = os.getenv('IMAP_FOLDER', 'INBOX')
    default_timeout = int(os.getenv('OTP_POLL_TIMEOUT', '180'))
    dedicated_mailbox = os.getenv('TEST_EMAIL_BASE') or os.getenv('TEST_EMAIL') or imap_user

    def _normalize_mailbox_identity(email_address):
        email_value = (email_address or '').strip().lower()
        if not email_value or '@' not in email_value:
            return email_value
        local_part, domain = email_value.split('@', 1)
        return f"{local_part.split('+', 1)[0]}@{domain}"

    if dedicated_mailbox and imap_user:
        if _normalize_mailbox_identity(imap_user) != _normalize_mailbox_identity(dedicated_mailbox):
            logger.warning(
                '[MAIL] IMAP_USER=%s differs from TEST_EMAIL_BASE=%s. For a dedicated mailbox, they should usually match for stable OTP polling.',
                imap_user,
                dedicated_mailbox,
            )

    def _get_otp(email_address, timeout_seconds=default_timeout):
        if not (imap_host and imap_user and imap_pass):
            raise RuntimeError('IMAP credentials not set in environment')

        import email as email_module
        import imaplib

        normalized_email = (email_address or '').strip().lower()
        logger.info('[MAIL] Waiting for OTP for email=%s in dedicated mailbox=%s', normalized_email, imap_user)
        deadline = time.time() + timeout_seconds
        while time.time() < deadline:
            try:
                if imap_ssl:
                    mailbox = imaplib.IMAP4_SSL(imap_host, imap_port)
                else:
                    mailbox = imaplib.IMAP4(imap_host, imap_port)
                mailbox.login(imap_user, imap_pass)
                mailbox.select(imap_folder)

                typ, data = mailbox.search(None, f'(TO "{normalized_email}")')
                if typ != 'OK' or not data or not data[0]:
                    typ, data = mailbox.search(None, 'ALL')
                    if typ != 'OK':
                        mailbox.logout()
                        time.sleep(1)
                        continue

                ids = data[0].split()
                if not ids:
                    mailbox.logout()
                    logger.warning('[MAIL] No messages matched email=%s yet; retrying in 2s...', normalized_email)
                    time.sleep(2)
                    continue

                for msg_id in ids[::-1]:
                    typ, msg_data = mailbox.fetch(msg_id, '(RFC822)')
                    if typ != 'OK':
                        continue
                    msg = email_module.message_from_bytes(msg_data[0][1])
                    body = ''
                    if msg.is_multipart():
                        for part in msg.walk():
                            if part.get_content_type() == 'text/plain':
                                payload = part.get_payload(decode=True)
                                if not payload:
                                    continue
                                for charset in [part.get_content_charset(), 'utf-8', 'cp1251', 'latin-1']:
                                    if not charset:
                                        continue
                                    try:
                                        body = payload.decode(charset, errors='strict')
                                        break
                                    except Exception:
                                        continue
                                if not body:
                                    body = payload.decode('utf-8', errors='ignore')
                                break
                    else:
                        payload = msg.get_payload(decode=True)
                        if payload:
                            for charset in [msg.get_charset(), 'utf-8', 'cp1251', 'latin-1']:
                                if not charset:
                                    continue
                                try:
                                    body = payload.decode(charset, errors='strict')
                                    break
                                except Exception:
                                    continue
                            if not body:
                                body = payload.decode('utf-8', errors='ignore')
                        else:
                            body = ''

                    headers_text = ' '.join(
                        str(value or '')
                        for value in [msg.get('From'), msg.get('To'), msg.get('Delivered-To'), msg.get('Subject')]
                    )
                    message_context = f'{headers_text} {body}'.lower()
                    if normalized_email and normalized_email not in message_context:
                        continue

                    otp = extract_otp_from_body(body)
                    if not otp:
                        logger.warning('[MAIL] Email %s matched message but no OTP-like digits found yet; from=%s subject=%s', normalized_email, msg.get('From'), msg.get('Subject'))
                        continue
                    logger.info('[MAIL] Matched email=%s to message from=%s subject=%s otp=%s', email_address, msg.get('From'), msg.get('Subject'), otp)
                    mailbox.logout()
                    return otp
                mailbox.logout()
                logger.warning('[MAIL] No message matched email=%s in current mailbox scan; retrying...', normalized_email)
            except Exception as exc:
                logger.exception('[MAIL] IMAP poll error for email=%s: %s', normalized_email, exc)
                try:
                    mailbox.logout()
                except Exception:
                    pass
                time.sleep(1)
                continue

        raise TimeoutError(f'OTP email not received within timeout for {email_address}')

    return _get_otp
