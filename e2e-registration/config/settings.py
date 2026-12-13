import os

BASE_URL = os.getenv('BASE_URL', 'https://example.com')
OTP_POLL_TIMEOUT = int(os.getenv('OTP_POLL_TIMEOUT', '60'))
