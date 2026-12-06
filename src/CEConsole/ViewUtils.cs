using libCompEmp;

namespace CEConsole;

public static class ViewUtils
{
    //заголовок
    public static void PrintHeader(string title)
    {
        Console.Clear();
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine($" {title}");
        Console.WriteLine("═══════════════════════════════════════");
    }

    //разделитель
    public static void PrintSeparator()
    {
        Console.WriteLine("---------------------------------------");
    }

    //обычное сообщение
    public static void PrintMessage(string message)
    {
        Console.WriteLine(message);
    }

    //сообщеение об ошибке красным цветом
    public static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}