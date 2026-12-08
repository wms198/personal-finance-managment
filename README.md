# Personal Finance Management App

A desktop app for tracking your personal income and expenses. Record transactions by category, browse them grouped by day, edit or delete them, and see where your money comes from and goes with interactive pie charts.

Built with **.NET MAUI** (C#/XAML), **LiveCharts2**, and a local **MySQL** database.

<img width="857" alt="Screenshot of the app's main page" src="https://github.com/wms198/personal-finance-managment/assets/130672683/81ef8b4d-569e-44fb-a6dc-461f56082bc7">

## Features

- **Add income and expenses.** Choose a category, enter an amount, and pick a date.
  - Expense categories: vegetable, fruit, meat, fish, sundries, sports
  - Income categories: salary, financing, rent, bonus
- **Transaction history.** All transactions appear on the main page, grouped by date (newest first). Incomes show in green and expenses in red.
- **Edit and delete.** Change the amount or date of any transaction, or remove it.
- **Pie charts.** View your incomes or expenses broken down by category, and switch between the two charts with one click.

## Tech stack

| Part | Technology |
| --- | --- |
| UI framework | [.NET MAUI](https://learn.microsoft.com/dotnet/maui/) on .NET 10 |
| Charts | [LiveChartsCore.SkiaSharpView.Maui](https://livecharts.dev/) 2.0.0-rc2 |
| MVVM helpers | [CommunityToolkit.Mvvm](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/) 8.2.2 |
| Database | MySQL, accessed through [MySqlConnector](https://mysqlconnector.net/) 2.3.7 |

Target platforms: **macOS (Mac Catalyst)**, plus **Windows** when built on a Windows machine.

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) with the MAUI workload:

  ```bash
  dotnet workload install maui
  ```

- On macOS: Xcode, with its license accepted (`sudo xcodebuild -license accept`)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) to run the database (or your own MySQL server, see below)

### 1. Set up the database

The app connects to a database called `accountBook` on `127.0.0.1` as user `root` with an empty password.

#### With Docker (recommended)

From the repository folder, start the database:

```bash
docker compose up -d
```

This builds a MySQL 8.4 container from [`docker/Dockerfile`](docker/Dockerfile), creates the `accountBook` database and the `transaction` table, and listens on `127.0.0.1:3306`. Your transactions are kept in a Docker volume, so they survive restarts.

- Stop it: `docker compose stop`
- Start it again: `docker compose start`
- Delete it **and all its data**: `docker compose down -v`

If something else already uses port 3306 (for example a MySQL installed with Homebrew), stop that first, or run `MYSQL_PORT=3307 docker compose up -d` and change the port in `connectionString` in [`MauiLivecharts2/DBtransaction.cs`](MauiLivecharts2/DBtransaction.cs) to match (`Server=127.0.0.1;Port=3307;...`).

#### With your own MySQL server

Create the database and the `transaction` table:

```sql
CREATE DATABASE accountBook;
USE accountBook;

CREATE TABLE `transaction` (
    id       INT AUTO_INCREMENT PRIMARY KEY,
    category VARCHAR(50)    NOT NULL,
    value    DECIMAL(10, 2) NOT NULL,  -- positive = income, negative = expense
    date     DATE           NOT NULL,
    imageUrl VARCHAR(100)
);
```

To use different connection settings, edit `connectionString` in [`MauiLivecharts2/DBtransaction.cs`](MauiLivecharts2/DBtransaction.cs).

### 2. Run the app

```bash
git clone https://github.com/wms198/personal-finance-managment.git
cd personal-finance-managment/MauiLivecharts2
dotnet build -t:Run -f net10.0-maccatalyst
```

On Windows, use `-f net10.0-windows10.0.19041.0` instead. You can also open `MauiLivecharts2.sln` in JetBrains Rider or Visual Studio and run it from there.

## How to use

1. **Add a transaction.** On the main page, click the expense button (left) or the income button (right) to show the categories. Click a category, enter the amount, choose a date, and click **Insert**.
2. **Edit a transaction.** Click the pencil icon next to it, change the amount or date, and click **Update**.
3. **Delete a transaction.** Click the bin icon next to it.
4. **See charts.** Click **Visualise me**, choose *Income* or *Expenses*, and use the pie chart button to switch between them.

## Project structure

```
MauiLivecharts2/
├── MainPage.xaml(.cs)            # Main page: category buttons and transaction list
├── MainpageViewModel/
│   └── MainPageViewModel.cs      # Holds the transactions grouped by date
├── DetailPageExpenses.xaml(.cs)  # Form for adding and editing a transaction
├── PiechartModel.xaml(.cs)       # Pie chart page
├── PiechartViewModel.cs          # Builds pie chart data for incomes/expenses
├── DBtransaction.cs              # All MySQL queries (select, insert, update, delete)
├── Transaction.cs                # Transaction model + income/expense colour converter
├── Group_list.cs                 # Transactions grouped by date
└── Resources/                    # Icons, fonts, styles
```

## How amounts are stored

Each transaction is one row in the `transaction` table. Incomes are stored as positive values and expenses as negative values, so the pie charts and colours are worked out from the sign of `value`.
