import os
from pathlib import Path


def update_env_file(path, key, value):
    env_path = Path(path)
    entries = {}

    if env_path.exists():
        for line in env_path.read_text(encoding='utf-8').splitlines():
            stripped = line.strip()
            if not stripped or stripped.startswith('#') or '=' not in stripped:
                continue
            name, raw_value = stripped.split('=', 1)
            entries[name.strip()] = raw_value.strip()

    entries[key] = str(value)
    os.environ[key] = str(value)

    with env_path.open('w', encoding='utf-8') as file:
        for name in sorted(entries.keys()):
            file.write(f'{name}={entries[name]}\n')

    return str(value)
