USE PracticeDB;
GO

-- Task 01: проверка созданных таблиц.
SELECT t.name AS TableName FROM sys.tables AS t WHERE t.schema_id = SCHEMA_ID(N'dbo') ORDER BY t.name;
GO
-- Task 02: контроль количества исходных строк.
SELECT N'Departments' AS TableName, COUNT_BIG(*) AS RowCount FROM dbo.Departments
UNION ALL SELECT N'Employees', COUNT_BIG(*) FROM dbo.Employees
UNION ALL SELECT N'Projects', COUNT_BIG(*) FROM dbo.Projects
UNION ALL SELECT N'EmployeeProjects', COUNT_BIG(*) FROM dbo.EmployeeProjects;
GO
