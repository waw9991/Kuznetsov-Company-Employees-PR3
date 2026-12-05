namespace CEConsole;

public static class ConsoleInput
{
    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (input is null)
                return 0;
            if (int.TryParse(input, out var value))
                return value;

            Console.WriteLine("Введите корректное целое число.");
        }
    }

    public static string? ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine();
    }

    public static bool Confirm(string prompt = "Подтвердите действие (да/нет): ")
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine()?.Trim().ToLowerInvariant();
            if (input is null)
                return false;
            if (input is "y" or "yes" or "да" or "д")
                return true;
            if (input is "n" or "no" or "нет" or "н")
                return false;

            Console.WriteLine("Введите y/n, yes/no или да/нет.");
        }
    }
}
