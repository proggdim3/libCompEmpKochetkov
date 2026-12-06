namespace CEConsole;

public static class ConsoleInput
{
    //чит целое число если буквы просит ввести заново
    public static int ReadInt(string prompt)
    {
        Console.Write(prompt);
        while (true)
        {
            string? input = Console.ReadLine();
            if (int.TryParse(input, out int result))
                return result;
            Console.WriteLine("Ошибка: введите целое число.");
            Console.Write(prompt);
        }
    }

    //чит строка
    public static string? ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine();
    }
    //подтверждение (y/n да/нет)
    public static bool Confirm(string prompt = "Вы уверены? (y(да)/n(нет)): ")
    {
        Console.Write(prompt);
        while (true)
        {
            string? input = Console.ReadLine()?.Trim().ToLower();
            if (input == "y" || input == "yes" || input == "да" || input == "д") return true;
            if (input == "n" || input == "no" || input == "нет" || input == "н") return false;
            Console.Write("Пожалуйста, введите y (да) или n (нет): ");
        }
    }
}