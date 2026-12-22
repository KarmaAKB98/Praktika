USE PracticeDB;
GO

-- Task 01: проверка созданных таблиц.
SELECT t.name AS TableName FROM sys.tables AS t WHERE t.schema_id = SCHEMA_ID(N'dbo') ORDER BY t.name;
GO
