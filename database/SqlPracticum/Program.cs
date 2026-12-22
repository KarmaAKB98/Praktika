using Microsoft.Data.SqlClient;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Задание 28 — чтение сотрудников из SQL Server");
string? connectionString = Environment.GetEnvironmentVariable("PRACTICE_DB_CONNECTION");
if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.WriteLine("Задайте переменную PRACTICE_DB_CONNECTION.");
    return;
}

try
{
    await using var connection = new SqlConnection(connectionString);
    await connection.OpenAsync();
    await using var command = new SqlCommand(
        "SELECT EmployeeId, EmployeeName, Salary FROM dbo.Employees ORDER BY EmployeeId;", connection);
    await using var reader = await command.ExecuteReaderAsync();

    Console.WriteLine("ID  Сотрудник                         Зарплата");
    while (await reader.ReadAsync())
        Console.WriteLine($"{reader.GetInt32(0),-3} {reader.GetString(1),-32} {reader.GetDecimal(2),10:N2}");
}
catch (SqlException ex)
{
    Console.WriteLine($"Ошибка SQL Server ({ex.Number}): {ex.Message}");
}
