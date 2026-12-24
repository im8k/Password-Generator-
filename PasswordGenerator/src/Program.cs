using System.Security.Cryptography;
using System.Text;

const int length = 20;
const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*()-_=+[]{};:,.?/";
const int maxCount = 1_000_000;
const int consoleLimit = 1_000;

Console.OutputEncoding = Encoding.UTF8;
Console.Title = "IM8K // PASSWORD GENERATOR";

while (true)
{
    Console.Clear();
    PrintBanner();
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("  [SECURE MODE] cryptographic random generation");
    Console.WriteLine($"  [CONFIG]      length {length} | max {maxCount:N0}");
    Console.ResetColor();
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("  > ");
    Console.ResetColor();
    Console.Write($"Nombre de mots de passe (1 à {maxCount:N0}, Q pour quitter) : ");
    string? input = Console.ReadLine()?.Trim();

    if (string.Equals(input, "q", StringComparison.OrdinalIgnoreCase))
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("\n  [SESSION CLOSED]");
        Console.ResetColor();
        break;
    }

    if (!int.TryParse(input, out int count) || count < 1 || count > maxCount)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"  [ERROR] Entre un entier de 1 à {maxCount:N0}, ou Q pour quitter.");
        Console.ResetColor();
        Console.WriteLine("  Appuie sur Entrée pour réessayer...");
        Console.ReadLine();
        continue;
    }

    Console.WriteLine();
    if (count <= consoleLimit)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("  [GENERATED PASSWORDS]");
        Console.ResetColor();
        for (int i = 1; i <= count; i++)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write($"  [{i:0000}] ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(GeneratePassword());
            Console.ResetColor();
        }
    }
    else
    {
        var outputPath = Path.Combine(AppContext.BaseDirectory, "mots_de_passe.txt");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  [EXPORT] Writing passwords to file...");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"  [PATH]   {outputPath}");
        Console.ResetColor();

        using (var writer = new StreamWriter(outputPath, false, new UTF8Encoding(false), 64 * 1024))
        {
            for (int i = 1; i <= count; i++)
            {
                writer.WriteLine(GeneratePassword());
                if (i % 100_000 == 0 || i == count)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write($"\r  [BUILD] {i:N0} / {count:N0}   ");
                    Console.ResetColor();
                }
            }
        }

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("  [DONE] Fichier créé : mots_de_passe.txt");
        Console.ResetColor();
    }

    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("  Appuie sur Entrée pour générer un autre lot...");
    Console.ResetColor();
    Console.ReadLine();
}

void PrintBanner()
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("  +--------------------------------------------------+");
    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine("  |     I M 8 K   //   PASSWORD GENERATOR            |");
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("  |     MADE BY im8k                                 |");
    Console.WriteLine("  +--------------------------------------------------+");
    Console.ResetColor();
    Console.WriteLine();
}

string GeneratePassword()
{
    var chars = new char[length];
    for (int j = 0; j < chars.Length; j++)
        chars[j] = alphabet[RandomNumberGenerator.GetInt32(alphabet.Length)];
    return new string(chars);
}