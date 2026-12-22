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
-- Task 03: базовые фильтры.
SELECT EmployeeName, Salary FROM dbo.Employees WHERE Salary > 50000 ORDER BY Salary DESC;
SELECT EmployeeName, HireDate FROM dbo.Employees WHERE HireDate >= '20230101' AND HireDate < '20240101';
SELECT EmployeeName FROM dbo.Employees WHERE EmployeeName LIKE N'А%';
SELECT EmployeeName FROM dbo.Employees WHERE DepartmentId = 2;
SELECT EmployeeName, Salary FROM dbo.Employees WHERE Salary BETWEEN 40000 AND 60000;
GO
-- Task 04: TOP и сортировки.
SELECT TOP (3) EmployeeName, Salary FROM dbo.Employees ORDER BY Salary DESC, EmployeeId;
SELECT TOP (5) EmployeeName, HireDate FROM dbo.Employees ORDER BY HireDate, EmployeeId;
SELECT EmployeeName, DepartmentId, Salary FROM dbo.Employees ORDER BY DepartmentId, Salary DESC;
GO
-- Task 05: агрегаты.
SELECT COUNT(*) AS EmployeeCount, SUM(Salary) AS SalaryTotal, ROUND(AVG(Salary),2) AS SalaryAverage,
       MIN(Salary) AS SalaryMin, MAX(Salary) AS SalaryMax,
       SUM(CASE WHEN Salary > 50000 THEN 1 ELSE 0 END) AS Above50000
FROM dbo.Employees;
GO
-- Task 06: статистика по отделам.
SELECT DepartmentId, COUNT(*) AS EmployeeCount, AVG(Salary) AS AverageSalary, SUM(Salary) AS SalaryTotal
FROM dbo.Employees GROUP BY DepartmentId ORDER BY AVG(Salary) DESC;
GO
-- Task 07: фильтрация агрегированных групп.
SELECT DepartmentId, COUNT(*) AS EmployeeCount, AVG(Salary) AS AverageSalary, SUM(Salary) AS SalaryTotal
FROM dbo.Employees GROUP BY DepartmentId HAVING COUNT(*) > 2;
SELECT DepartmentId, COUNT(*) AS EmployeeCount, AVG(Salary) AS AverageSalary, SUM(Salary) AS SalaryTotal
FROM dbo.Employees GROUP BY DepartmentId HAVING AVG(Salary) > 55000;
SELECT DepartmentId, COUNT(*) AS EmployeeCount, AVG(Salary) AS AverageSalary, SUM(Salary) AS SalaryTotal
FROM dbo.Employees GROUP BY DepartmentId HAVING SUM(Salary) > 150000;
GO
-- Task 08: сотрудники и отделы.
SELECT e.EmployeeName, d.DepartmentName, e.Salary
FROM dbo.Employees AS e INNER JOIN dbo.Departments AS d ON d.DepartmentId = e.DepartmentId
ORDER BY d.DepartmentName, e.Salary DESC;
GO
-- Task 09: сотрудники без проектов.
SELECT e.EmployeeId, e.EmployeeName
FROM dbo.Employees AS e LEFT JOIN dbo.EmployeeProjects AS ep ON ep.EmployeeId = e.EmployeeId
WHERE ep.EmployeeId IS NULL;
GO
-- Task 10: сотрудники, отделы и проекты.
SELECT e.EmployeeName, d.DepartmentName, p.ProjectName, ep.Hours
FROM dbo.Employees AS e
INNER JOIN dbo.Departments AS d ON d.DepartmentId = e.DepartmentId
INNER JOIN dbo.EmployeeProjects AS ep ON ep.EmployeeId = e.EmployeeId
INNER JOIN dbo.Projects AS p ON p.ProjectId = ep.ProjectId
ORDER BY d.DepartmentName, e.EmployeeName, p.ProjectName;
GO
-- Task 11: self-join руководителей.
SELECT e.EmployeeName, m.EmployeeName AS ManagerName
FROM dbo.Employees AS e LEFT JOIN dbo.Employees AS m ON m.EmployeeId = e.ManagerId
ORDER BY e.EmployeeId;
GO
-- Task 12: зарплата выше средней и максимальная зарплата.
SELECT EmployeeName, Salary FROM dbo.Employees WHERE Salary > (SELECT AVG(Salary) FROM dbo.Employees);
SELECT EmployeeName, Salary FROM dbo.Employees WHERE Salary = (SELECT MAX(Salary) FROM dbo.Employees);
GO
-- Task 13: отклонение от средней зарплаты своего отдела.
SELECT e.EmployeeName, e.Salary, e.DepartmentId,
       ROUND(e.Salary - (SELECT AVG(e2.Salary) FROM dbo.Employees AS e2 WHERE e2.DepartmentId = e.DepartmentId), 2) AS DifferenceFromDepartmentAverage
FROM dbo.Employees AS e ORDER BY e.DepartmentId, e.EmployeeId;
GO
-- Task 14: EXISTS и NOT EXISTS, без JOIN.
SELECT e.EmployeeId, e.EmployeeName FROM dbo.Employees AS e
WHERE EXISTS (SELECT 1 FROM dbo.EmployeeProjects AS ep WHERE ep.EmployeeId = e.EmployeeId);
SELECT e.EmployeeId, e.EmployeeName FROM dbo.Employees AS e
WHERE NOT EXISTS (SELECT 1 FROM dbo.EmployeeProjects AS ep WHERE ep.EmployeeId = e.EmployeeId);
GO
-- Task 15: UNION / UNION ALL.
SELECT EmployeeId, EmployeeName FROM dbo.Employees WHERE Salary > 60000
UNION
SELECT EmployeeId, EmployeeName FROM dbo.Employees WHERE HireDate < '20220101';
SELECT EmployeeId, EmployeeName FROM dbo.Employees WHERE Salary > 60000
UNION ALL
SELECT EmployeeId, EmployeeName FROM dbo.Employees WHERE HireDate < '20220101';
GO
-- Task 16: UPDATE — preview, update, verify. Запускать после init.sql.
SELECT EmployeeId, EmployeeName, Salary FROM dbo.Employees WHERE DepartmentId = 1;
UPDATE dbo.Employees SET Salary = Salary * 1.10 WHERE DepartmentId = 1;
SELECT EmployeeId, EmployeeName, Salary FROM dbo.Employees WHERE DepartmentId = 1;
SELECT EmployeeId, EmployeeName, Salary FROM dbo.Employees WHERE HireDate < '20220101';
UPDATE dbo.Employees SET Salary = Salary + 5000 WHERE HireDate < '20220101';
SELECT EmployeeId, EmployeeName, Salary FROM dbo.Employees WHERE HireDate < '20220101';
SELECT EmployeeId, EmployeeName, HireDate FROM dbo.Employees WHERE EmployeeId = 4;
UPDATE dbo.Employees SET HireDate = '20221201' WHERE EmployeeId = 4;
SELECT EmployeeId, EmployeeName, HireDate FROM dbo.Employees WHERE EmployeeId = 4;
GO
-- Task 17: DELETE — запускать отдельно на свежей базе.
SELECT COUNT(*) AS ZeroHourAssignments FROM dbo.EmployeeProjects WHERE Hours = 0;
DELETE FROM dbo.EmployeeProjects WHERE Hours = 0;
SELECT COUNT(*) AS RemainingZeroHourAssignments FROM dbo.EmployeeProjects WHERE Hours = 0;
SELECT COUNT(*) AS Employee9Before FROM dbo.Employees WHERE EmployeeId = 9;
DELETE FROM dbo.EmployeeProjects WHERE EmployeeId = 9;
DELETE FROM dbo.Employees WHERE EmployeeId = 9;
SELECT COUNT(*) AS Employee9After FROM dbo.Employees WHERE EmployeeId = 9;
CREATE TABLE #DeleteDemo (Id INT NOT NULL);
INSERT #DeleteDemo VALUES (1),(2),(3);
DELETE FROM #DeleteDemo WHERE Id = 2; SELECT COUNT(*) AS AfterDeleteWithWhere FROM #DeleteDemo;
DELETE FROM #DeleteDemo; SELECT COUNT(*) AS AfterDeleteWithoutWhere FROM #DeleteDemo;
DROP TABLE #DeleteDemo;
GO
-- Task 18: ROLLBACK и COMMIT — запускать отдельно на свежей базе.
DECLARE @OriginalSalary DECIMAL(10,2) = (SELECT Salary FROM dbo.Employees WHERE EmployeeId = 1);
BEGIN TRANSACTION;
UPDATE dbo.Employees SET Salary = Salary + 1000 WHERE EmployeeId = 1;
SELECT Salary AS SalaryInsideTransaction FROM dbo.Employees WHERE EmployeeId = 1;
ROLLBACK TRANSACTION;
SELECT Salary AS SalaryAfterRollback FROM dbo.Employees WHERE EmployeeId = 1;
BEGIN TRANSACTION;
UPDATE dbo.Employees SET Salary = Salary + 1000 WHERE EmployeeId = 1;
COMMIT TRANSACTION;
SELECT Salary AS SalaryAfterCommit, @OriginalSalary AS OriginalSalary FROM dbo.Employees WHERE EmployeeId = 1;
GO
-- Task 19: view.
CREATE OR ALTER VIEW dbo.vw_EmployeeDetails AS
SELECT e.EmployeeName, d.DepartmentName, p.ProjectName, ep.Hours
FROM dbo.Employees AS e
INNER JOIN dbo.Departments AS d ON d.DepartmentId = e.DepartmentId
LEFT JOIN dbo.EmployeeProjects AS ep ON ep.EmployeeId = e.EmployeeId
LEFT JOIN dbo.Projects AS p ON p.ProjectId = ep.ProjectId;
GO
SELECT * FROM dbo.vw_EmployeeDetails ORDER BY DepartmentName, EmployeeName, ProjectName;
DROP VIEW dbo.vw_EmployeeDetails;
GO
-- Task 20: индексы и статистика IO. План и logical reads зависят от SQL Server и объёма данных.
SET STATISTICS IO ON;
SELECT EmployeeId, EmployeeName, Salary, DepartmentId FROM dbo.Employees WHERE DepartmentId = 1 AND Salary > 50000;
CREATE INDEX IX_Employees_DepartmentId ON dbo.Employees(DepartmentId);
CREATE INDEX IX_Employees_Salary ON dbo.Employees(Salary);
SELECT EmployeeId, EmployeeName, Salary, DepartmentId FROM dbo.Employees WHERE DepartmentId = 1 AND Salary > 50000;
SET STATISTICS IO OFF;
GO
-- Task 21: stored procedures.
CREATE OR ALTER PROCEDURE dbo.sp_GetEmployeesByDepartment @DeptId INT AS
BEGIN SET NOCOUNT ON; SELECT EmployeeId, EmployeeName, Salary FROM dbo.Employees WHERE DepartmentId=@DeptId ORDER BY EmployeeName; END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_GetAverageSalaryByDepartment @DeptId INT, @AverageSalary DECIMAL(10,2) OUTPUT AS
BEGIN SET NOCOUNT ON; SELECT @AverageSalary=AVG(Salary) FROM dbo.Employees WHERE DepartmentId=@DeptId; END;
GO
EXEC dbo.sp_GetEmployeesByDepartment @DeptId=1;
DECLARE @AverageSalary DECIMAL(10,2); EXEC dbo.sp_GetAverageSalaryByDepartment @DeptId=1, @AverageSalary=@AverageSalary OUTPUT; SELECT @AverageSalary AS AverageSalary;
GO
-- Task 22: scalar and inline table-valued functions.
CREATE OR ALTER FUNCTION dbo.fn_GetAnnualSalary(@MonthlySalary DECIMAL(10,2)) RETURNS DECIMAL(12,2) AS
BEGIN RETURN @MonthlySalary * 12; END;
GO
CREATE OR ALTER FUNCTION dbo.fn_GetEmployeesBySalaryRange(@Min DECIMAL(10,2), @Max DECIMAL(10,2)) RETURNS TABLE AS
RETURN (SELECT EmployeeId, EmployeeName, Salary FROM dbo.Employees WHERE Salary BETWEEN @Min AND @Max);
GO
SELECT dbo.fn_GetAnnualSalary(50000) AS AnnualSalary;
SELECT * FROM dbo.fn_GetEmployeesBySalaryRange(50000,65000) ORDER BY Salary;
GO
-- Task 23: window ranks, with tie demonstration.
SELECT EmployeeName, DepartmentId, Salary,
       ROW_NUMBER() OVER (ORDER BY Salary DESC, EmployeeId) AS RowNumber,
       RANK() OVER (PARTITION BY DepartmentId ORDER BY Salary DESC) AS DepartmentRank,
       DENSE_RANK() OVER (PARTITION BY DepartmentId ORDER BY Salary DESC) AS DenseDepartmentRank
FROM dbo.Employees;
WITH SalarySample AS (SELECT * FROM (VALUES (N'A',50000),(N'B',50000),(N'C',40000)) AS v(EmployeeName,Salary))
SELECT EmployeeName, Salary, RANK() OVER(ORDER BY Salary DESC) AS RankValue, DENSE_RANK() OVER(ORDER BY Salary DESC) AS DenseRankValue FROM SalarySample;
GO
-- Task 24: window aggregates.
SELECT EmployeeName, DepartmentId, Salary,
       SUM(Salary) OVER(PARTITION BY DepartmentId) AS DepartmentSalaryTotal,
       AVG(Salary) OVER(PARTITION BY DepartmentId) AS DepartmentSalaryAverage,
       Salary-AVG(Salary) OVER(PARTITION BY DepartmentId) AS DifferenceFromAverage
FROM dbo.Employees ORDER BY DepartmentId, EmployeeId;
GO
-- Task 25: CTE for above-average employees and top departments.
WITH AvgSalary AS (SELECT AVG(Salary) AS AverageSalary FROM dbo.Employees)
SELECT e.EmployeeName,e.Salary FROM dbo.Employees AS e CROSS JOIN AvgSalary AS a WHERE e.Salary>a.AverageSalary;
WITH DepartmentAverages AS (SELECT d.DepartmentId,d.DepartmentName,AVG(e.Salary) AS AverageSalary FROM dbo.Departments AS d LEFT JOIN dbo.Employees AS e ON e.DepartmentId=d.DepartmentId GROUP BY d.DepartmentId,d.DepartmentName)
SELECT TOP (3) DepartmentName,AverageSalary FROM DepartmentAverages ORDER BY AverageSalary DESC;
GO
-- Task 26: CASE categories.
SELECT EmployeeName,Salary,
       CASE WHEN Salary>60000 THEN N'High' WHEN Salary>=40000 THEN N'Medium' ELSE N'Low' END AS SalaryLevel,
       HireDate,
       CASE WHEN HireDate<'20200101' THEN N'Senior' WHEN HireDate<'20230101' THEN N'Mid' ELSE N'Junior' END AS Tenure
FROM dbo.Employees ORDER BY EmployeeId;
GO
-- Task 27: date functions.
SELECT EmployeeName,HireDate,DATEDIFF(YEAR,HireDate,GETDATE()) AS YearsOfService,
       DATEDIFF(MONTH,HireDate,GETDATE()) AS MonthsOfService,DATEADD(YEAR,1,HireDate) AS FirstAnniversary,
       FORMAT(HireDate,'dd.MM.yyyy') AS FormattedHireDate
FROM dbo.Employees ORDER BY EmployeeId;
GO
