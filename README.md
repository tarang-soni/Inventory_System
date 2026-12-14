# Product and Component Manager

A Windows desktop application for managing products and the components they are built from. Built with **C#, WPF, MVVM, LINQ and SQL Server 2022**.

## Features

- **Products:** add, edit and delete (with confirmation). Codes are required and unique.
- **Components:** add, edit and delete the components of the selected product.
- **Cost calculation:** each component's total (Quantity × Unit Cost), plus the total for each product, both updated live.
- **Search and filter:** search by product code or name, and filter by status (All / Active / Inactive).
- **SQL Server storage:** all data is saved in SQL Server through parameterized ADO.NET queries.
- **Auto refresh:** data reloads from the database every 2 minutes (or on demand with **Refresh**). The current selection is kept, and the refresh is skipped while a form has unsaved edits.
- **Validation and error handling:** form validation, database constraints as a second line of defence, and friendly messages when the database is unavailable.
- **Logging:** actions and errors (with full exception details) are written to a daily log file. A global handler catches unexpected errors.
- **Localization:** English and Hindi, switchable at runtime from the **Language** dropdown.

## Requirements

- Windows 10 or 11
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server 2022 (Developer or Express edition) running on the local machine
- SQL Server Management Studio (SSMS), or `sqlcmd`, to run the database scripts
- Visual Studio 2022 (optional, for building and debugging)

## Setup

### 1. Create the database

Run the two scripts in the `Database` folder, **in order**:

| Script | What it does |
|---|---|
| `01_CreateDatabase.sql` | Creates `ProductManagerDb` and the `Products` and `Components` tables with their constraints. Safe to re-run: it drops and recreates the tables (existing data is lost). |
| `02_SampleData.sql` | Inserts 3 sample products with 9 components. |

**In SSMS:** connect to `localhost` with Windows Authentication (tick *Trust server certificate*), open each script and press **F5**.

**With sqlcmd:**

```powershell
sqlcmd -S localhost -E -C -i Database\01_CreateDatabase.sql
sqlcmd -S localhost -E -C -i Database\02_SampleData.sql
```

### 2. Check the connection string

The connection string is in `Inventory_System/Data/ProductRepository.cs`:

```
Server=localhost;Database=ProductManagerDb;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=5;
```

It uses Windows Authentication against the default SQL Server instance on this machine. For a named instance (for example SQL Express), change `Server=localhost` to `Server=localhost\SQLEXPRESS`.

### 3. Build and run

**Visual Studio:** open `Inventory_System.sln` and press **F5**.

**Command line:**

```powershell
dotnet run --project Inventory_System
```

## Using the application

1. Select a product in the left grid to load it into the form and show its components on the right.
2. **Add / Update / Delete / New** buttons work on the product form (left) or the component form (right).
3. Type in **Search** or choose a **Status** to filter the product list.
4. **Refresh** reloads all data from the database immediately.
5. Use the **Language** dropdown (top right) to switch between English and Hindi.

## Logs

Log files are written next to the executable, one file per day:

```
Inventory_System\bin\Debug\net9.0-windows\Logs\app-YYYY-MM-DD.log
```

## Project structure

```
Inventory_System/
├── Database/
│   ├── 01_CreateDatabase.sql      Database, tables and constraints
│   └── 02_SampleData.sql          Sample data
├── docs/
│   ├── Architecture.md            Design and architecture explanation
│   └── TestCases.md               Test cases and results
└── Inventory_System/
    ├── App.xaml(.cs)              Application start-up, global error handler
    ├── MainWindow.xaml(.cs)       The view (layout and bindings)
    ├── Models/                    Product, ProductComponent
    ├── ViewModels/                MainViewModel, ProductsRefreshedEventArgs
    ├── Data/                      ProductRepository (all SQL)
    ├── Helpers/                   ObservableObject, RelayCommand, Logger, LocalizedStrings
    └── Resources/                 Strings.resx (English), Strings.hi.resx (Hindi)
```

See [docs/Architecture.md](docs/Architecture.md) for how the pieces fit together, and [docs/TestCases.md](docs/TestCases.md) for the test cases.

## Technologies

| Area | Technology |
|---|---|
| Language / runtime | C# 13, .NET 9 |
| UI | WPF with the MVVM pattern (no MVVM framework) |
| Data access | ADO.NET with `Microsoft.Data.SqlClient` 7.1.2 |
| Database | SQL Server 2022 |
| Queries in memory | LINQ to Objects |
| Localization | `.resx` resource files with `ResourceManager` |
