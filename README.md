# GreatBankApp

A C#/.NET banking application built with SQL Server, ADO.NET, Entity Framework Core, and ASP.NET Core Web API. The project demonstrates customer management, bank account operations, transaction processing, and automated unit testing.

## Features

### Customer Management
- Create customers.
- Retrieve all customers or a customer by ID.
- Update customer information.
- Delete customers.

### Bank Account Management
- Create bank accounts with an optional opening deposit.
- Retrieve accounts and accounts belonging to a customer.
- Deposit and withdraw funds.
- Freeze and activate accounts.
- Close accounts when their balance is zero.

### Transaction Management
- Record deposits and withdrawals.
- Maintain transaction history.
- Transfer funds between accounts.
- Use database transactions to protect transfers and prevent incomplete updates.
- Generate a shared transfer ID for related transfer records.

### API
- RESTful endpoints built with ASP.NET Core Web API.
- DTOs for request and response data.
- Input validation and appropriate HTTP status codes.

### Testing
- Automated unit tests using xUnit and Moq.

## Technologies

- C#
- .NET 10
- ASP.NET Core Web API
- SQL Server
- ADO.NET
- Entity Framework Core
- xUnit
- Moq
- Git and GitHub

## Project Structure

```text
GreatBank/
├── GreatBankApp/
│   ├── Data/
│   ├── DTOs/
│   ├── Interfaces/
│   ├── Migrations/
│   ├── Models/
│   ├── Repositories/
│   └── Services/
│
├── GreatBankApi/
│   ├── Controllers/
│   ├── Program.cs
│   └── appsettings.json
│
├── GreatBank.Tests/
│   └── Services/
│
└── GreatBank.slnx
```

## Getting Started

### Prerequisites

- .NET 10 SDK
- SQL Server
- Visual Studio Code or Visual Studio
- Git

### 1. Clone the repository

```bash
git clone https://github.com/R-Great-cloud/GreatBankApp.git
cd GreatBankApp
```

### 2. Configure the database

Ensure SQL Server is running and configure the connection string in the application's database configuration to match your SQL Server instance.

### 3. Apply database migrations

From the solution root, run:

```bash
dotnet ef database update --project ./GreatBankApp/GreatBankApp.csproj --startup-project ./GreatBankApi/GreatBankApi.csproj
```

### 4. Run the API

```bash
dotnet run --project ./GreatBankApi/GreatBankApi.csproj
```

The API is configured to run locally at:

```text
http://localhost:5258
```

The OpenAPI document is available at:

```text
http://localhost:5258/openapi/v1.json
```

### 5. Run the tests

```bash
dotnet test
```

## API Endpoints

### Customers

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/customers` | Retrieve all customers |
| GET | `/api/customers/{id}` | Retrieve a customer |
| POST | `/api/customers` | Create a customer |
| PUT | `/api/customers/{id}` | Update a customer |
| DELETE | `/api/customers/{id}` | Delete a customer |

### Bank Accounts

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/bankaccounts` | Retrieve all bank accounts |
| GET | `/api/bankaccounts/{id}` | Retrieve an account |
| GET | `/api/bankaccounts/customer/{customerId}` | Retrieve a customer's accounts |
| POST | `/api/bankaccounts` | Create a bank account |
| POST | `/api/bankaccounts/{id}/deposit` | Deposit funds |
| POST | `/api/bankaccounts/{id}/withdraw` | Withdraw funds |
| GET | `/api/bankaccounts/{id}/transactions` | Retrieve transaction history |
| POST | `/api/bankaccounts/transfer` | Transfer funds |
| PATCH | `/api/bankaccounts/{id}/freeze` | Freeze an account |
| PATCH | `/api/bankaccounts/{id}/activate` | Activate an account |
| PATCH | `/api/bankaccounts/{id}/close` | Close an account |

## Architecture

The application uses a layered structure to separate responsibilities:

- **Controllers:** Handle HTTP requests and responses.
- **Services:** Implement business rules and validation.
- **Repositories:** Handle database operations.
- **Models:** Represent application entities.
- **DTOs:** Define data exchanged through the API.
- **Data:** Contains database configuration and Entity Framework Core context.

Both ADO.NET and Entity Framework Core are used for database operations.

## Project Status

The project currently includes customer management, bank account management, deposits, withdrawals, internal transfers, transaction history, account status management, a REST API, and unit tests.

Further improvements and features are planned as development continues.

## Author

**Rapheal Great**

GitHub: [R-Great-cloud](https://github.com/R-Great-cloud)