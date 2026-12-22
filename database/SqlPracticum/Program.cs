using System.Globalization;
using Microsoft.Data.SqlClient;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Практикум по SQL Server — задания 28–29");
Console.WriteLine("Для подключения задайте переменную PRACTICE_DB_CONNECTION.");

while (true)
{
    Console.WriteLine("\n28. Прочитать сотрудников");
    Console.WriteLine("29. Добавить сотрудника");
    Console.WriteLine("0. Выход");
    Console.Write("Выбор: ");
    string? choice = Console.ReadLine()?.Trim();
    if (choice == "0") break;

    try
    {
        if (choice == "28") await ShowEmployeesAsync();
        else if (choice == "29") await AddEmployeeAsync();
        else Console.WriteLine("Выберите 28, 29 или 0.");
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

static string GetConnectionString() =>
    Environment.GetEnvironmentVariable("PRACTICE_DB_CONNECTION")
    ?? throw new InvalidOperationException("переменная PRACTICE_DB_CONNECTION не задана.");

static async Task ShowEmployeesAsync()
{
    await using var connection = new SqlConnection(GetConnectionString());
    await connection.OpenAsync();
    await using var command = new SqlCommand(
        "SELECT EmployeeId, EmployeeName, Salary FROM dbo.Employees ORDER BY EmployeeId;", connection);
    await using var reader = await command.ExecuteReaderAsync();
    Console.WriteLine("ID  Сотрудник                         Зарплата");
    while (await reader.ReadAsync())
        Console.WriteLine($"{reader.GetInt32(0),-3} {reader.GetString(1),-32} {reader.GetDecimal(2),10:N2}");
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
    await using var connection = new SqlConnection(GetConnectionString());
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
    int newId = Convert.ToInt32(await command.ExecuteScalarAsync(), CultureInfo.InvariantCulture);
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
        if (int.TryParse(Console.ReadLine(), out int value) && value > 0) return value;
        Console.WriteLine("Введите положительный целый ID отдела.");
    }
}
