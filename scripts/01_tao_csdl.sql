-- ============================================================
-- Người thực hiện: Tống Quang Đạt – MSSV 2410900022
-- Công việc: W2-01/W2-02 – 15 entity, DbContext, Fluent API, migration InitialCreate (tuần 2, nhánh feature/tuan-csdl)
-- Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
-- ============================================================

/* Tạo CSDL và tài khoản đăng nhập cho WarehouseManager DT12. Chạy trên SQL Server Express. */

IF DB_ID(N'WarehouseManagerDT12') IS NULL
BEGIN
    CREATE DATABASE WarehouseManagerDT12;
END
GO

USE WarehouseManagerDT12;
GO

/* Bảng danh mục – chạy theo thứ tự để thoả khoá ngoại. */
IF OBJECT_ID(N'dbo.Roles', N'U') IS NULL
CREATE TABLE dbo.Roles (
    Id      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,
    Code    NVARCHAR(20)  NOT NULL,
    Name    NVARCHAR(100) NOT NULL,
    CONSTRAINT UQ_Roles_Code UNIQUE (Code)
);
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
CREATE TABLE dbo.Users (
    Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    UserName     NVARCHAR(50)  NOT NULL,
    PasswordHash NVARCHAR(500) NOT NULL,
    FullName     NVARCHAR(100) NOT NULL,
    RoleId       INT NOT NULL,
    IsActive     BIT NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT 1,
    CreatedAt    DATETIME2 NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_Users_UserName UNIQUE (UserName),
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles(Id)
);
GO

IF OBJECT_ID(N'dbo.Warehouses', N'U') IS NULL
CREATE TABLE dbo.Warehouses (
    Id        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Warehouses PRIMARY KEY,
    Code      NVARCHAR(20)  NOT NULL,
    Name      NVARCHAR(150) NOT NULL,
    Address   NVARCHAR(250) NULL,
    IsDefault BIT NOT NULL CONSTRAINT DF_Warehouses_IsDefault DEFAULT 0,
    IsActive  BIT NOT NULL CONSTRAINT DF_Warehouses_IsActive DEFAULT 1,
    CONSTRAINT UQ_Warehouses_Code UNIQUE (Code)
);
GO

IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
CREATE TABLE dbo.Categories (
    Id       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Categories PRIMARY KEY,
    Code     NVARCHAR(20)  NOT NULL,
    Name     NVARCHAR(150) NOT NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_Categories_IsActive DEFAULT 1,
    CONSTRAINT UQ_Categories_Code UNIQUE (Code)
);
GO

IF OBJECT_ID(N'dbo.Units', N'U') IS NULL
CREATE TABLE dbo.Units (
    Id   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Units PRIMARY KEY,
    Code NVARCHAR(20) NOT NULL,
    Name NVARCHAR(50) NOT NULL,
    CONSTRAINT UQ_Units_Code UNIQUE (Code)
);
GO

IF OBJECT_ID(N'dbo.Items', N'U') IS NULL
CREATE TABLE dbo.Items (
    Id         INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Items PRIMARY KEY,
    Code       NVARCHAR(30)  NOT NULL,
    Name       NVARCHAR(200) NOT NULL,
    CategoryId INT NOT NULL,
    UnitId     INT NOT NULL,
    MinStock   DECIMAL(18,3) NOT NULL CONSTRAINT DF_Items_MinStock DEFAULT 0,
    IsActive   BIT NOT NULL CONSTRAINT DF_Items_IsActive DEFAULT 1,
    CONSTRAINT UQ_Items_Code UNIQUE (Code),
    CONSTRAINT FK_Items_Categories FOREIGN KEY (CategoryId) REFERENCES dbo.Categories(Id),
    CONSTRAINT FK_Items_Units FOREIGN KEY (UnitId) REFERENCES dbo.Units(Id)
);
GO

IF OBJECT_ID(N'dbo.Partners', N'U') IS NULL
CREATE TABLE dbo.Partners (
    Id      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Partners PRIMARY KEY,
    Name    NVARCHAR(200) NOT NULL,
    Phone   NVARCHAR(30)  NULL,
    Address NVARCHAR(250) NULL,
    Kind    INT NOT NULL CONSTRAINT DF_Partners_Kind DEFAULT 1
);
GO

IF OBJECT_ID(N'dbo.Receipts', N'U') IS NULL
CREATE TABLE dbo.Receipts (
    Id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Receipts PRIMARY KEY,
    Code        NVARCHAR(30) NOT NULL,
    ReceiptDate DATETIME2 NOT NULL,
    WarehouseId INT NOT NULL,
    PartnerId   INT NULL,
    Status      INT NOT NULL CONSTRAINT DF_Receipts_Status DEFAULT 0,
    Note        NVARCHAR(500) NULL,
    CreatedBy   INT NOT NULL,
    ConfirmedBy INT NULL,
    ConfirmedAt DATETIME2 NULL,
    RowVersion  ROWVERSION NOT NULL,
    CONSTRAINT UQ_Receipts_Code UNIQUE (Code),
    CONSTRAINT FK_Receipts_Warehouses FOREIGN KEY (WarehouseId) REFERENCES dbo.Warehouses(Id),
    CONSTRAINT FK_Receipts_Partners FOREIGN KEY (PartnerId) REFERENCES dbo.Partners(Id)
);
GO

IF OBJECT_ID(N'dbo.ReceiptLines', N'U') IS NULL
CREATE TABLE dbo.ReceiptLines (
    Id        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ReceiptLines PRIMARY KEY,
    ReceiptId INT NOT NULL,
    ItemId    INT NOT NULL,
    Quantity  DECIMAL(18,3) NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL CONSTRAINT DF_ReceiptLines_UnitPrice DEFAULT 0,
    CONSTRAINT FK_ReceiptLines_Receipts FOREIGN KEY (ReceiptId) REFERENCES dbo.Receipts(Id) ON DELETE CASCADE,
    CONSTRAINT FK_ReceiptLines_Items FOREIGN KEY (ItemId) REFERENCES dbo.Items(Id),
    CONSTRAINT CK_ReceiptLines_Quantity CHECK (Quantity > 0)
);
GO

IF OBJECT_ID(N'dbo.Issues', N'U') IS NULL
CREATE TABLE dbo.Issues (
    Id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Issues PRIMARY KEY,
    Code        NVARCHAR(30)  NOT NULL,
    IssueDate   DATETIME2 NOT NULL,
    WarehouseId INT NOT NULL,
    Recipient   NVARCHAR(150) NOT NULL,
    Purpose     NVARCHAR(250) NULL,
    Status      INT NOT NULL CONSTRAINT DF_Issues_Status DEFAULT 0,
    Note        NVARCHAR(500) NULL,
    CreatedBy   INT NOT NULL,
    ConfirmedBy INT NULL,
    ConfirmedAt DATETIME2 NULL,
    RowVersion  ROWVERSION NOT NULL,
    CONSTRAINT UQ_Issues_Code UNIQUE (Code),
    CONSTRAINT FK_Issues_Warehouses FOREIGN KEY (WarehouseId) REFERENCES dbo.Warehouses(Id)
);
GO

IF OBJECT_ID(N'dbo.IssueLines', N'U') IS NULL
CREATE TABLE dbo.IssueLines (
    Id       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_IssueLines PRIMARY KEY,
    IssueId  INT NOT NULL,
    ItemId   INT NOT NULL,
    Quantity DECIMAL(18,3) NOT NULL,
    CONSTRAINT FK_IssueLines_Issues FOREIGN KEY (IssueId) REFERENCES dbo.Issues(Id) ON DELETE CASCADE,
    CONSTRAINT FK_IssueLines_Items FOREIGN KEY (ItemId) REFERENCES dbo.Items(Id),
    CONSTRAINT CK_IssueLines_Quantity CHECK (Quantity > 0)
);
GO

IF OBJECT_ID(N'dbo.Inventories', N'U') IS NULL
CREATE TABLE dbo.Inventories (
    Id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Inventories PRIMARY KEY,
    WarehouseId INT NOT NULL,
    ItemId      INT NOT NULL,
    Quantity    DECIMAL(18,3) NOT NULL CONSTRAINT DF_Inventories_Quantity DEFAULT 0,
    RowVersion  ROWVERSION NOT NULL,
    CONSTRAINT UQ_Inventories_Warehouse_Item UNIQUE (WarehouseId, ItemId),
    CONSTRAINT FK_Inventories_Warehouses FOREIGN KEY (WarehouseId) REFERENCES dbo.Warehouses(Id),
    CONSTRAINT FK_Inventories_Items FOREIGN KEY (ItemId) REFERENCES dbo.Items(Id),
    CONSTRAINT CK_Inventories_Quantity CHECK (Quantity >= 0)
);
GO

IF OBJECT_ID(N'dbo.StockMovements', N'U') IS NULL
CREATE TABLE dbo.StockMovements (
    Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_StockMovements PRIMARY KEY,
    WarehouseId  INT NOT NULL,
    ItemId       INT NOT NULL,
    MovementType INT NOT NULL,
    DocumentType INT NOT NULL,
    DocumentId   INT NOT NULL,
    DocumentCode NVARCHAR(30) NOT NULL,
    Quantity     DECIMAL(18,3) NOT NULL,
    BalanceAfter DECIMAL(18,3) NOT NULL,
    UserId       INT NOT NULL,
    OccurredAt   DATETIME2 NOT NULL CONSTRAINT DF_StockMovements_OccurredAt DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_StockMovements_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(Id)
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_StockMovements_Warehouse_Item_Time')
CREATE INDEX IX_StockMovements_Warehouse_Item_Time
    ON dbo.StockMovements (WarehouseId, ItemId, OccurredAt);
GO

IF OBJECT_ID(N'dbo.Stocktakes', N'U') IS NULL
CREATE TABLE dbo.Stocktakes (
    Id            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Stocktakes PRIMARY KEY,
    Code          NVARCHAR(30) NOT NULL,
    StocktakeDate DATETIME2 NOT NULL,
    WarehouseId   INT NOT NULL,
    Status        INT NOT NULL CONSTRAINT DF_Stocktakes_Status DEFAULT 0,
    Note          NVARCHAR(500) NULL,
    CreatedBy     INT NOT NULL,
    ConfirmedBy   INT NULL,
    ConfirmedAt   DATETIME2 NULL,
    RowVersion    ROWVERSION NOT NULL,
    CONSTRAINT UQ_Stocktakes_Code UNIQUE (Code),
    CONSTRAINT FK_Stocktakes_Warehouses FOREIGN KEY (WarehouseId) REFERENCES dbo.Warehouses(Id)
);
GO

IF OBJECT_ID(N'dbo.StocktakeLines', N'U') IS NULL
CREATE TABLE dbo.StocktakeLines (
    Id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_StocktakeLines PRIMARY KEY,
    StocktakeId INT NOT NULL,
    ItemId      INT NOT NULL,
    SystemQty   DECIMAL(18,3) NOT NULL,
    ActualQty   DECIMAL(18,3) NOT NULL,
    Reason      NVARCHAR(250) NULL,
    CONSTRAINT FK_StocktakeLines_Stocktakes FOREIGN KEY (StocktakeId) REFERENCES dbo.Stocktakes(Id) ON DELETE CASCADE,
    CONSTRAINT FK_StocktakeLines_Items FOREIGN KEY (ItemId) REFERENCES dbo.Items(Id)
);
GO
