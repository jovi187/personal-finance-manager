## Personal Finance Manager

**A personal finance management application built with C# and .NET 9.**

The Personal Finance Manager is a long-term software development project focused on personal finance management. Starting as a console application, the project will gradually evolve into a comprehensive finance management platform.

![C#](https://img.shields.io/badge/C%23-.NET%209-512BD4?logo=dotnet&logoColor=white)
![Platform](https://img.shields.io/badge/Platform-Console%20Application-blue)
![Status](https://img.shields.io/badge/Status-In%20Development-orange)
![Version](https://img.shields.io/badge/Version-0.2.1-green)

---

## Features

| Feature | Description |
|---|---|
| User Profiles | Create a personal user profile |
| Multiple Accounts | Create and store multiple bank accounts |
| Deposits | Deposit money into an account |
| Withdrawals | Withdraw money with balance validation |
| Balance Tracking | Automatically update and display account balances |
| Transaction History | Record initial balances, deposits and successful withdrawals |
| Input Validation | Validate user input and prevent invalid operations |
| Account Overview | Display all created accounts and their balances |

**Current limitation:** Multiple accounts can be created and displayed. Selecting and switching between accounts is still in development.

## Current Version

**v0.2.1 – Multiple Account Creation**

The application currently supports user profile creation, multiple bank accounts, transaction tracking, deposits, withdrawals and an overview of all created accounts.

Development is focused on implementing account selection and complete multi-account management.

## Technologies

- **Programming Language:** C#
- **Framework:** .NET 9
- **Development Environment:** Visual Studio 2022
- **Version Control:** Git and GitHub

## Project Structure

```text
PersonalFinanceManager/
│
├── Program.cs
├── User.cs
├── Transaction.cs
│
└── README.md
```

| File | Description |
|---|---|
| `Program.cs` | Main application logic and console menu |
| `User.cs` | User profile and account-related classes |
| `Transaction.cs` | Transaction data and properties |

## Development Roadmap

| Version | Planned Development |
|---|---|
| **v0.3** | Complete account management and account selection |
| **v1.0** | Complete C# console application with SQL database integration |
| **v2.0** | Web application |
| **v3.0** | Advanced finance features: budgets, categories, statistics and dashboards |
| **v4.0** | Python and AI integration |

## Getting Started

### Requirements

- .NET 9 SDK
- Visual Studio 2022 or another compatible C# IDE

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/jovi187/personal-finance-manager.git
   ```

2. Open the solution in Visual Studio.
3. Build and run the application.

## Author

Student developer interested in software development, business and technology.

---

*This project is actively developed as a long-term software development project.*