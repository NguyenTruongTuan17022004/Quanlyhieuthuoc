USE master;
GO

IF NOT EXISTS(SELECT * FROM sys.databases WHERE name = 'QLHieuThuoc')
BEGIN
    CREATE DATABASE QLHieuThuoc;
END
GO

USE QLHieuThuoc;
GO

-- Users Table (Admin, Staff)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type in (N'U'))
BEGIN
    CREATE TABLE Users (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Username NVARCHAR(50) NOT NULL UNIQUE,
        Password NVARCHAR(100) NOT NULL, -- Store plain text for simplicity as requested, or hash in real app
        FullName NVARCHAR(100),
        Role NVARCHAR(20) NOT NULL -- 'Admin', 'Staff'
    );
    
    -- Insert Default Admin
    IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'admin')
    BEGIN
        INSERT INTO Users(Username, Password, FullName, Role) VALUES ('admin', '123456', 'Administrator', 'Admin');
    END
END

-- Suppliers Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Suppliers]') AND type in (N'U'))
BEGIN
    CREATE TABLE Suppliers (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Name NVARCHAR(100) NOT NULL,
        Phone NVARCHAR(20),
        Address NVARCHAR(200)
    );
END

-- Categories (Optional, but good for organization)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Categories]') AND type in (N'U'))
BEGIN
    CREATE TABLE Categories (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Name NVARCHAR(50) NOT NULL
    );
END

-- Medicines Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Medicines]') AND type in (N'U'))
BEGIN
    CREATE TABLE Medicines (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Name NVARCHAR(100) NOT NULL,
        CategoryId INT FOREIGN KEY REFERENCES Categories(Id),
        Price DECIMAL(18, 2) NOT NULL,
        StockQuantity INT NOT NULL DEFAULT 0,
        ExpiryDate DATE,
        SupplierId INT FOREIGN KEY REFERENCES Suppliers(Id)
    );
END

-- Customers Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Customers]') AND type in (N'U'))
BEGIN
    CREATE TABLE Customers (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Name NVARCHAR(100) NOT NULL,
        Phone NVARCHAR(20),
        Points INT DEFAULT 0
    );
END

-- Invoices Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Invoices]') AND type in (N'U'))
BEGIN
    CREATE TABLE Invoices (
        Id INT PRIMARY KEY IDENTITY(1,1),
        CustomerId INT FOREIGN KEY REFERENCES Customers(Id),
        Date DATETIME DEFAULT GETDATE(),
        TotalAmount DECIMAL(18, 2),
        CreatedBy INT FOREIGN KEY REFERENCES Users(Id)
    );
END

-- Invoice Details Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[InvoiceDetails]') AND type in (N'U'))
BEGIN
    CREATE TABLE InvoiceDetails (
        Id INT PRIMARY KEY IDENTITY(1,1),
        InvoiceId INT FOREIGN KEY REFERENCES Invoices(Id),
        MedicineId INT FOREIGN KEY REFERENCES Medicines(Id),
        Quantity INT NOT NULL,
        Price DECIMAL(18, 2) NOT NULL -- Price at time of sale
    );
END
GO
