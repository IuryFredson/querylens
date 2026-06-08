IF DB_ID('QueryLensDemo') IS NULL
BEGIN
    CREATE DATABASE QueryLensDemo;
END
GO

USE QueryLensDemo;
GO

IF OBJECT_ID('dbo.Customers') IS NULL
BEGIN
    CREATE TABLE dbo.Customers
    (
        Id INT IDENTITY PRIMARY KEY,
        Email NVARCHAR(320) NOT NULL,
        Region NVARCHAR(80) NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );

    CREATE INDEX IX_Customers_Email ON dbo.Customers(Email);
END
GO

IF OBJECT_ID('dbo.Orders') IS NULL
BEGIN
    CREATE TABLE dbo.Orders
    (
        Id INT IDENTITY PRIMARY KEY,
        CustomerId INT NOT NULL,
        Status NVARCHAR(40) NOT NULL,
        Total DECIMAL(12, 2) NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_Orders_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(Id)
    );

    CREATE INDEX IX_Orders_CustomerId ON dbo.Orders(CustomerId);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Customers)
BEGIN
    INSERT INTO dbo.Customers (Email, Region)
    VALUES
        ('ana@example.test', 'CE'),
        ('bruno@example.test', 'SP'),
        ('carla@example.test', 'RJ');

    INSERT INTO dbo.Orders (CustomerId, Status, Total)
    VALUES
        (1, 'Paid', 149.90),
        (1, 'Pending', 299.00),
        (2, 'Paid', 89.50),
        (3, 'Cancelled', 44.00);
END
GO

