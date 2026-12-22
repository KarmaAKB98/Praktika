using System.Globalization;
using Microsoft.Data.SqlClient;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Практикум по SQL Server — задания 28–30");
Console.WriteLine("Для подключения задайте переменную PRACTICE_DB_CONNECTION.");

while (true)
{
    Console.WriteLine("\n28. Прочитать сотрудников");
    Console.WriteLine("29. Добавить сотрудника");
    Console.WriteLine("30. Отчёт по отделам");
    Console.WriteLine("0. Выход");
    Console.Write("Выбор: ");
    string? choice = Console.ReadLine()?.Trim();

    if (choice == "0") break;

    try
    {
        switch (choice)
        {
            case "28":
                await SqlTasks.ShowEmployeesAsync();
                break;
            case "29":
                await AddEmployeeAsync();
                break;
            case "30":
                await SqlTasks.ShowDepartmentReportAsync();
                break;
            default:
                Console.WriteLine("Выберите 28, 29, 30 или 0.");
                break;
        }
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"Настройка подключения: {ex.Message}");
    }
    catch (SqlException ex)
    {
        Console.WriteLine($"Ошибка SQL Server ({ex.Number}): {ex.Message}");
    }
}

static async Task AddEmployeeAsync()
{
    Console.Write("Имя сотрудника: ");
    string name = (Console.ReadLine() ?? "").Trim();
    if (name.Length is < 1 or > 100)
    {
        Console.WriteLine("Имя должно содержать от 1 до 100 символов.");
        return;
    }

    decimal salary = ReadDecimal("Зарплата: ");
    int departmentId = ReadInt("ID отдела: ");
    int newId = await SqlTasks.AddEmployeeAsync(name, salary, departmentId);
    Console.WriteLine($"Сотрудник добавлен. EmployeeId: {newId}");
}

static decimal ReadDecimal(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal value)
            && value >= 0 && value <= 99_999_999.99m)
            return value;
        Console.WriteLine("Введите неотрицательное число (до 99 999 999,99).");
    }
}

static int ReadInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
            return value;
        Console.WriteLine("Введите положительный целый ID отдела.");
    }
}

internal static class SqlTasks
{
    private static string ConnectionString =>
        Environment.GetEnvironmentVariable("PRACTICE_DB_CONNECTION")
        ?? throw new InvalidOperationException("переменная PRACTICE_DB_CONNECTION не задана.");

    public static async Task ShowEmployeesAsync()
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync();
        const string sql = "SELECT EmployeeId, EmployeeName, Salary FROM dbo.Employees ORDER BY EmployeeId;";
        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        Console.WriteLine("ID  Сотрудник                         Зарплата");
        while (await reader.ReadAsync())
            Console.WriteLine($"{reader.GetInt32(0),-3} {reader.GetString(1),-32} {reader.GetDecimal(2),10:N2}");
    }

    public static async Task<int> AddEmployeeAsync(string name, decimal salary, int departmentId)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync();
        const string sql = """
            INSERT INTO dbo.Employees (EmployeeName, Salary, HireDate, DepartmentId, ManagerId)
            OUTPUT INSERTED.EmployeeId
            VALUES (@Name, @Salary, CONVERT(date, GETDATE()), @DepartmentId, NULL);
            """;
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Name", System.Data.SqlDbType.NVarChar, 100).Value = name;
        var salaryParameter = command.Parameters.Add("@Salary", System.Data.SqlDbType.Decimal);
        salaryParameter.Precision = 10;
        salaryParameter.Scale = 2;
        salaryParameter.Value = salary;
        command.Parameters.Add("@DepartmentId", System.Data.SqlDbType.Int).Value = departmentId;
        return Convert.ToInt32(await command.ExecuteScalarAsync(), CultureInfo.InvariantCulture);
    }

    public static async Task ShowDepartmentReportAsync()
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync();
        const string sql = """
            SELECT d.DepartmentName,
                   COUNT(e.EmployeeId) AS EmployeeCount,
                   AVG(e.Salary) AS AverageSalary
            FROM dbo.Departments AS d
            LEFT JOIN dbo.Employees AS e ON e.DepartmentId = d.DepartmentId
            GROUP BY d.DepartmentId, d.DepartmentName
            ORDER BY d.DepartmentName;
            """;
        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();
        Console.WriteLine("Отдел                            Сотрудников  Средняя зарплата");
        while (await reader.ReadAsync())
        {
            string average = reader.IsDBNull(2) ? "нет данных" : reader.GetDecimal(2).ToString("N2", CultureInfo.CurrentCulture);
            Console.WriteLine($"{reader.GetString(0),-32} {reader.GetInt32(1),-12} {average}");
        }
    }
}
