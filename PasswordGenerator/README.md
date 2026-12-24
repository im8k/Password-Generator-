# IM8K Password Generator

A styled console app that generates cryptographically random 20-character passwords.

## Windows app

Run `release/GenerateurMotsDePasse.exe`. Keep the `.dll`, `.deps.json`, and `.runtimeconfig.json` files beside the `.exe`. The app needs the .NET 11 runtime.

## Python version

Run `src/password_generator.py` with Python 3.

## Use

Enter a number from 1 to 1,000,000. Up to 1,000 passwords are shown in the console. Larger batches are saved as `passwords.txt` beside the program or script, with progress shown in the console. Enter `Q` to quit.

The console banner displays `MADE BY im8k`.