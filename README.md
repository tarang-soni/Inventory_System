# Product and Component Manager

A WPF desktop app to manage products and their components. Data is stored in SQL Server.

## Requirements

- Windows 10 or 11
- .NET 9 SDK
- SQL Server 2022
- SQL Server Management Studio (SSMS)
- Visual Studio 2022

## NuGet package

- `Microsoft.Data.SqlClient` **version 7.1.2**

Visual Studio downloads it automatically on the first build. Do not update it to version 8.0 or later: version 8 only supports .NET 10, and on this .NET 9 project it fails at runtime with "not supported on this platform".

## Setup

### 1. Create the database

1. Open SSMS.
2. Connect to `localhost` with **Windows Authentication**. Tick **Trust server certificate**.
3. Open `Database/01_CreateDatabase.sql` and press **F5**.
4. Open `Database/02_SampleData.sql` and press **F5**.

Note: running `01_CreateDatabase.sql` again deletes all data.

### 2. Configure the connection

The connection string is in `Inventory_System/Data/ProductRepository.cs`:

```
Server=localhost;Database=ProductManagerDb;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=5;
```

If your SQL Server is not the default instance, change `Server=localhost`. For example, for SQL Express use `Server=localhost\SQLEXPRESS`.

### 3. Run the app

1. Open `Inventory_System.sln` in Visual Studio.
2. Press **F5**.

## Logs

Log files are saved in:

```
Inventory_System/bin/Debug/net9.0-windows/Logs/
```
