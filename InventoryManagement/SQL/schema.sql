-- ============================================================
-- Inventory Management System - Database Schema
-- MS SQL Server
-- ============================================================

CREATE DATABASE InventoryDB;
GO

USE InventoryDB;
GO

-- ============================================================
-- Users Table
-- ============================================================
CREATE TABLE Users (
    UserId      INT IDENTITY(1,1) PRIMARY KEY,
    Username    NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    Role        NVARCHAR(50)  NOT NULL DEFAULT 'Staff',  -- Admin / Staff
    CreatedAt   DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

-- ============================================================
-- Suppliers Table
-- ============================================================
CREATE TABLE Suppliers (
    SupplierId   INT IDENTITY(1,1) PRIMARY KEY,
    Name         NVARCHAR(150) NOT NULL,
    ContactPerson NVARCHAR(100),
    Email        NVARCHAR(150),
    Phone        NVARCHAR(20),
    Address      NVARCHAR(300),
    IsActive     BIT           NOT NULL DEFAULT 1,
    CreatedAt    DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

-- ============================================================
-- Products Table
-- ============================================================
CREATE TABLE Products (
    ProductId    INT IDENTITY(1,1) PRIMARY KEY,
    Name         NVARCHAR(150) NOT NULL,
    SKU          NVARCHAR(50)  NOT NULL UNIQUE,
    Description  NVARCHAR(500),
    Category     NVARCHAR(100),
    UnitPrice    DECIMAL(18,2) NOT NULL DEFAULT 0,
    QuantityInStock INT        NOT NULL DEFAULT 0,
    ReorderLevel INT           NOT NULL DEFAULT 10,
    SupplierId   INT           NULL,
    IsActive     BIT           NOT NULL DEFAULT 1,
    CreatedAt    DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Products_Suppliers FOREIGN KEY (SupplierId)
        REFERENCES Suppliers(SupplierId)
);
GO

-- ============================================================
-- StockTransactions Table
-- ============================================================
CREATE TABLE StockTransactions (
    TransactionId   INT IDENTITY(1,1) PRIMARY KEY,
    ProductId       INT           NOT NULL,
    TransactionType NVARCHAR(10)  NOT NULL,   -- 'IN' or 'OUT'
    Quantity        INT           NOT NULL,
    Remarks         NVARCHAR(300),
    TransactionDate DATETIME      NOT NULL DEFAULT GETDATE(),
    CreatedBy       NVARCHAR(100),
    CONSTRAINT FK_Stock_Products FOREIGN KEY (ProductId)
        REFERENCES Products(ProductId)
);
GO

-- ============================================================
-- Seed Data
-- ============================================================

-- Default admin user  (password: Admin@123  — stored as plain text here for demo;
--  in production use a proper hash)
INSERT INTO Users (Username, PasswordHash, Role)
VALUES ('admin', 'Admin@123', 'Admin');

INSERT INTO Suppliers (Name, ContactPerson, Email, Phone, Address)
VALUES
    ('TechSupplies Ltd',  'Alice Johnson', 'alice@techsupplies.com',  '555-1001', '10 Tech Park, NY'),
    ('Global Parts Co',   'Bob Smith',     'bob@globalparts.com',     '555-1002', '22 Industrial Ave, TX'),
    ('QuickStock Inc',    'Carol White',   'carol@quickstock.com',    '555-1003', '5 Warehouse Blvd, CA');

INSERT INTO Products (Name, SKU, Description, Category, UnitPrice, QuantityInStock, ReorderLevel, SupplierId)
VALUES
    ('Laptop 15"',        'LAP-001', '15-inch business laptop',      'Electronics', 899.99,  25, 5,  1),
    ('Wireless Mouse',    'MOU-001', 'Ergonomic wireless mouse',     'Accessories', 29.99,   80, 15, 1),
    ('USB-C Hub',         'HUB-001', '7-in-1 USB-C hub',            'Accessories', 49.99,   60, 10, 2),
    ('Office Chair',      'CHR-001', 'Adjustable ergonomic chair',   'Furniture',   249.99,  12, 5,  3),
    ('Standing Desk',     'DSK-001', 'Height-adjustable desk',       'Furniture',   499.99,  8,  3,  3),
    ('Mechanical Keyboard','KEY-001','Mechanical gaming keyboard',   'Accessories', 89.99,   45, 10, 2),
    ('Monitor 27"',       'MON-001', '27-inch 4K monitor',          'Electronics', 399.99,  18, 5,  1),
    ('Webcam HD',         'CAM-001', '1080p HD webcam',             'Electronics', 69.99,   30, 8,  2);

INSERT INTO StockTransactions (ProductId, TransactionType, Quantity, Remarks, CreatedBy)
VALUES
    (1, 'IN',  30, 'Initial stock',        'admin'),
    (1, 'OUT',  5, 'Sold to client A',     'admin'),
    (2, 'IN',  100,'Initial stock',        'admin'),
    (2, 'OUT', 20, 'Sold to client B',     'admin'),
    (3, 'IN',  70, 'Initial stock',        'admin'),
    (3, 'OUT', 10, 'Internal use',         'admin'),
    (4, 'IN',  15, 'Initial stock',        'admin'),
    (4, 'OUT',  3, 'Sold to client C',     'admin'),
    (5, 'IN',  10, 'Initial stock',        'admin'),
    (5, 'OUT',  2, 'Sold to client D',     'admin');
GO
