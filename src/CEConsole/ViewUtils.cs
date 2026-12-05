using libCompEmp;

namespace CEConsole;

public static class ViewUtils
{
    private const string Separator = "══════════════════════════════════════════════";

    public static void PrintHeader(string title)
    {
        if (!Console.IsOutputRedirected)
        {
            try { Console.Clear(); }
            catch (IOException) { /* A redirected terminal has no screen buffer to clear. */ }
        }
        PrintSeparator();
        Console.WriteLine($"  {title}");
        PrintSeparator();
    }

    public static void PrintCompanyInfo(Company company)
    {
        Console.WriteLine($"[ID: {company.Id}] {company.Name} (сотрудников: {company.Employees.Count})");
    }

    public static void PrintEmployeeInfo(Employee employee)
    {
        Console.WriteLine($"[Emp.ID: {employee.Id}] {employee.Name} → Компания ID: {employee.CompanyId}");
    }

    public static void PrintSeparator() => Console.WriteLine(Separator);
    public static void PrintMessage(string message) => Console.WriteLine(message);

    public static void PrintError(string message)
    {
        var oldColor = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ForegroundColor = oldColor;
    }

    public static void WaitForKey()
    {
        Console.WriteLine();
        Console.Write("Нажмите Enter, чтобы продолжить...");
        Console.ReadLine();
    }
}
