using System;

namespace FoodCampus.Application;

/// <summary>
/// Helper class for robust console input validation.
/// </summary>
public static class ConsoleInputHelper
{
    public static int GetInt(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            if (int.TryParse(Console.ReadLine(), out int result))
                return result;
            Console.WriteLine("Error: Please enter a valid integer.");
        }
    }

    public static long GetLong(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            if (long.TryParse(Console.ReadLine(), out long result))
                return result;
            Console.WriteLine("Error: Please enter a valid 13-digit identifier.");
        }
    }

    public static decimal GetDecimal(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal result))
                return result;
            Console.WriteLine("Error: Please enter a valid decimal value.");
        }
    }

    public static string GetString(string prompt, int maxLength = 100)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            string? result = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(result) && result.Length <= maxLength)
                return result;
            Console.WriteLine($"Error: Input cannot be empty and must be under {maxLength} characters.");
        }
    }
}
