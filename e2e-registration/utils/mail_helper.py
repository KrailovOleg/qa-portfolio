import re


EMAIL_RE = re.compile(r'[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}')
OTP_RE = re.compile(r'(?<!\d)(\d{4,6})(?!\d)')


def extract_otp_from_body(body: str):
    if not body:
        return None

    normalized = body.replace('\r', ' ').replace('\n', ' ')
    normalized = EMAIL_RE.sub(' ', normalized)

    candidates = OTP_RE.findall(normalized)
    if not candidates:
        fallback = re.findall(r'\d{4,6}', normalized)
        if not fallback:
            return None
        candidates = fallback

    four_digit = [value for value in candidates if len(value) == 4]
    if four_digit:
        return four_digit[-1]

    return candidates[-1]
