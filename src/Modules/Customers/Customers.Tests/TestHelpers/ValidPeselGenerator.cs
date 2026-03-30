namespace Customers.Tests.TestHelpers;

/// <summary>
/// Generator prawidłowych numerów PESEL do testów.
/// </summary>
public static class ValidPeselGenerator
{
    private static readonly int[] Weights = { 1, 3, 7, 9, 1, 3, 7, 9, 1, 3 };

    /// <summary>
    /// Generuje prawidłowy numer PESEL na podstawie pierwszych 10 cyfr.
    /// </summary>
    /// <param name="first10Digits">Pierwsze 10 cyfr PESEL.</param>
    /// <returns>Pełny 11-cyfrowy PESEL z prawidłową sumą kontrolną.</returns>
    public static string GenerateValidPesel(string first10Digits)
    {
        if (first10Digits.Length != 10)
            throw new ArgumentException("Must provide exactly 10 digits");

        int sum = 0;
        for (int i = 0; i < 10; i++)
            sum += (first10Digits[i] - '0') * Weights[i];
        
        int checkDigit = (10 - (sum % 10)) % 10;
        return first10Digits + checkDigit;
    }

    /// <summary>
    /// Zwraca przykładowy prawidłowy PESEL do testów.
    /// </summary>
    public static string GetValidPesel() => GenerateValidPesel("8001010012"); // Wynik: 80010100127
}