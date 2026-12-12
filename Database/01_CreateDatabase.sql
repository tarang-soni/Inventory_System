IF DB_ID('ProductManagerDb') IS NULL
	CREATE DATABASE ProductManagerDb;
GO

USE ProductManagerDb;
GO
IF OBJECT_ID('dbo.Components','U') IS NOT NULL
	DROP TABLE dbo.Components;
IF OBJECT_ID('dbo.Products','U') IS NOT NULL
DROP TABLE dbo.Products;
GO

CREATE TABLE dbo.Products
(
	ProductId	INT IDENTITY(1,1) NOT NULL
				CONSTRAINT PK_Products PRIMARY KEY,
	ProductCode	NVARCHAR(20) NOT NULL 
				CONSTRAINT UQ_Products_ProductCode UNIQUE,
	ProductName	NVARCHAR(100) NOT NULL,
	Status		NVARCHAR(10) NOT NULL 
				CONSTRAINT DF_Products_Status DEFAULT ('Active')
				CONSTRAINT CK_Products_Status
				CHECK (Status IN ('Active','Inactive'))
);
GO

CREATE TABLE dbo.Components
(
	ComponentId		INT IDENTITY(1,1) NOT NULL
					CONSTRAINT PK_Components PRIMARY KEY,
	ProductId		INT NOT NULL 
					CONSTRAINT FK_Components_Products 
					FOREIGN KEY REFERENCES dbo.Products(ProductId) 
					ON DELETE CASCADE,
	ComponentName	NVARCHAR(100) NOT NULL,
	Quantity		INT NOT NULL 
					CONSTRAINT CK_Components_Quantity CHECK (Quantity > 0),
	UnitCost		DECIMAL(18,2) NOT NULL 
					CONSTRAINT CK_Components_UnitCost CHECK(UnitCost >= 0)
);
GO

CREATE INDEX IX_Components_ProductId ON dbo.Components(ProductId)