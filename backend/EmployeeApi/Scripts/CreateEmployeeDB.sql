-- Optional: create EmployeeDB manually in SSMS if preferred.
-- Connection: (localdb)\MSSQLLocalDB with Windows Authentication

IF DB_ID(N'EmployeeDB') IS NULL
BEGIN
    CREATE DATABASE EmployeeDB;
END
GO
