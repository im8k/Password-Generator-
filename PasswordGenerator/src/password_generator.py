import secrets
import string
from pathlib import Path

PASSWORD_LENGTH = 20
MAX_COUNT = 1_000_000
CONSOLE_LIMIT = 1_000


def generate_password() -> str:
    characters = string.ascii_letters + string.digits + string.punctuation
    return "".join(secrets.choice(characters) for _ in range(PASSWORD_LENGTH))


def show_banner() -> None:
    print("\n  +--------------------------------------------------+")
    print("  |     I M 8 K   //   PASSWORD GENERATOR            |")
    print("  |     MADE BY im8k                                 |")
    print("  +--------------------------------------------------+")
    print("  [SECURE MODE] cryptographically random generation")
    print(f"  [CONFIG] length {PASSWORD_LENGTH} | max {MAX_COUNT:,}\n")


if __name__ == "__main__":
    while True:
        show_banner()
        entry = input(f"  > Number of passwords (1 to {MAX_COUNT:,}, Q to quit): ").strip()
        if entry.lower() == "q":
            print("\n  [SESSION CLOSED]")
            break
        try:
            count = int(entry)
            if not 1 <= count <= MAX_COUNT:
                raise ValueError
        except ValueError:
            print(f"  [ERROR] Enter a whole number from 1 to {MAX_COUNT:,}, or Q to quit.")
            input("  Press Enter to try again...")
            continue

        if count <= CONSOLE_LIMIT:
            print("\n  [GENERATED PASSWORDS]")
            for number in range(1, count + 1):
                print(f"  [{number:04}] {generate_password()}")
        else:
            path = Path(__file__).resolve().with_name("passwords.txt")
            print(f"\n  [EXPORT] Writing passwords to file: {path}")
            with path.open("w", encoding="utf-8", buffering=1024 * 1024) as output:
                for number in range(1, count + 1):
                    output.write(generate_password() + "\n")
                    if number % 100_000 == 0 or number == count:
                        print(f"\r  [BUILD] {number:,} / {count:,}   ", end="", flush=True)
            print("\n  [DONE] File created: passwords.txt")

        input("\n  Press Enter to generate another batch...")