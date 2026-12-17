# GreatBankApp

GreatBankApp is a C# console-based customer management application built using .NET and Microsoft SQL Server.

The project demonstrates practical C# programming, database integration, and object-oriented programming concepts through customer management operations.

## Features

- View all customers
- Search customers by ID
- Add new customers
- Update customer information
- Delete customers with confirmation
- Search customers by city
- Retrieve and manage customer records using C# models and collections

## Technologies Used

- C#
- .NET
- Microsoft SQL Server
- ADO.NET
- Microsoft.Data.SqlClient
- LINQ
- Git and GitHub

## Project Structure

- `Program.cs` – Application menu and user interaction.
- `Customer.cs` – Customer data model.
- `CustomerService.cs` – Customer management operations.
- `Database.cs` – Database connection configuration.

## Database Setup

1. Install Microsoft SQL Server.
2. Create a database named `GreatBankDB`.
3. Create the required tables: `Customers`, `BankAccounts`, and `Transactions`.
4. Configure the database connection string in `Database.cs` for your local environment.
5. Run the application using `dotnet run`.

## Running the Application

Clone the repository:

```bash
git clone YOUR_REPOSITORY_URL
```

Navigate into the project directory:

```bash
cd GreatBankApp
```

Run the application:

```bash
dotnet run
```

## Learning Objectives

This project was developed to strengthen practical knowledge of C#, SQL Server, database operations, object-oriented programming, and writing maintainable application code.
