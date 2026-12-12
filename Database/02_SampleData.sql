USE ProductManagerDb;
GO

DECLARE @currPId INT;

INSERT INTO dbo.Products(ProductCode,ProductName,Status)
VALUES
('P001','BP Monitor','Active'),
('P002','Thermometer','Inactive'),
('P003','Pulse Oximeter','Active');
--BP Monitor
SET @currPId = (SELECT ProductId FROM dbo.Products WHERE ProductCode = 'P001');
INSERT INTO dbo.Components (ProductId,ComponentName,Quantity,UnitCost)
VALUES
    (@currPId, 'Pressure Sensor', 1, 850.00),
    (@currPId, 'Cuff',            1, 400.00),
    (@currPId, 'LCD Display',     1, 300.00);
--Thermometer
SET @currPId = (SELECT ProductId FROM dbo.Products WHERE ProductCode = 'P002');
INSERT INTO dbo.Components (ProductId, ComponentName, Quantity, UnitCost)
VALUES
    (@currPId, 'Temperature Probe', 1, 120.00),
    (@currPId, 'Battery',           2,  25.00);
--Oximeter
SET @currPId = (SELECT ProductId FROM dbo.Products WHERE ProductCode = 'P003');
INSERT INTO dbo.Components (ProductId, ComponentName, Quantity, UnitCost)
VALUES
    (@currPId, 'Optical Sensor',  1, 650.00),
    (@currPId, 'OLED Display',    1, 275.50),
    (@currPId, 'AAA Battery',     2,  18.75),
    (@currPId, 'Plastic Housing', 1,  90.00);
GO
