using System.Text;

namespace CaesarCipher;

/// <summary>
/// Логика шифра Цезаря - поддерживает русский и английский алфавиты.
/// </summary>
public static class CaesarCipherLogic
{
    private const string RussianUpper = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
    private const string RussianLower = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
    private const string EnglishUpper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string EnglishLower = "abcdefghijklmnopqrstuvwxyz";

    /// <summary>
    /// Шифрует или расшифровывает текст шифром Цезаря.
    /// </summary>
    /// <param name="text">Исходный текст</param>
    /// <param name="shift">Сдвиг (1–25)</param>
    /// <param name="decrypt">true - расшифровка, false - шифрование</param>
    /// <returns>Результат шифрования/расшифровки</returns>
    public static string Process(string text, int shift, bool decrypt)
    {
        int effectiveShift = decrypt ? -shift : shift;
        var result = new StringBuilder(text.Length);

        foreach (char c in text)
        {
            result.Append(ShiftChar(c, effectiveShift));
        }

        return result.ToString();
    }

    private static char ShiftChar(char c, int shift)
    {
        string? alphabet = null;
        int index = -1;

        if (RussianUpper.Contains(c))
        {
            alphabet = RussianUpper;
            index = alphabet.IndexOf(c);
        }
        else if (RussianLower.Contains(c))
        {
            alphabet = RussianLower;
            index = alphabet.IndexOf(c);
        }
        else if (EnglishUpper.Contains(c))
        {
            alphabet = EnglishUpper;
            index = alphabet.IndexOf(c);
        }
        else if (EnglishLower.Contains(c))
        {
            alphabet = EnglishLower;
            index = alphabet.IndexOf(c);
        }

        if (alphabet == null || index < 0)
            return c; // не буква,  возвращаем как есть

        int newIndex = ((index + shift) % alphabet.Length + alphabet.Length) % alphabet.Length;
        return alphabet[newIndex];
    }
}
