# Практикум по базам данных

Отдельная часть практикума посвящена Microsoft SQL Server. Скрипты рассчитаны на учебную базу `PracticeDB`.

## Подготовка базы

1. Откройте `init.sql` в SQL Server Management Studio (SSMS) и выполните его. Скрипт создаёт таблицы и заполняет их исходными данными. 
2. Откройте `tasks.sql` в SSMS и выполняйте нужные блоки по номерам. Для повторяемых результатов перед заданиями, меняющими данные (16–18), снова выполните `init.sql`.
3. Примеры заданий 28–30 находятся в `SqlPracticum` и запускаются из CMD или PowerShell:

```powershell
cd database/SqlPracticum
$env:PRACTICE_DB_CONNECTION = "Server=localhost;Database=PracticeDB;Integrated Security=True;TrustServerCertificate=True"
dotnet run
```


## Состав базы

- `Departments` — отделы;
- `Employees` — сотрудники, включая ссылку на руководителя;
- `Projects` — проекты;
- `EmployeeProjects` — связь сотрудников и проектов с количеством часов.

## Ожидаемые результаты

Файл [`sql-notes.md`](sql-notes.md) содержит краткие пояснения и ожидаемые результаты на исходных данных из `init.sql`. 