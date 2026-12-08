# Personal Finance Manager

**A personal finance management application built with C# and .NET 9.**

This project aims to provide a structured way to manage personal finances, bank accounts and transactions. Development starts with a console application and will gradually expand towards a database-powered web application.

![C#](https://img.shields.io/badge/C%23-.NET%209-512BD4?logo=dotnet&logoColor=white)
![Platform](https://img.shields.io/badge/Platform-Console%20Application-blue)
![Status](https://img.shields.io/badge/Status-In%20Development-orange)

---

## Features

| Feature | Description |
|---|---|
| User Profiles | Create a personal user profile |
| Bank Accounts | Create a bank account |
| Deposits | Add money to an account |
| Withdrawals | Withdraw money with balance validation |
| Balance Tracking | Automatically update and display the account balance |
| Transaction History | Record initial balances, deposits and successful withdrawals |
| Input Validation | Validate user input and prevent invalid operations |

## Current Version

**v0.2 – Transaction History**

The application currently provides a working console-based finance manager with user profile creation, bank account creation, deposit and withdrawal functionality, balance tracking and transaction history.

Each account maintains its own transaction history, including its initial balance and all successful deposits and withdrawals.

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

| Version | Planned Features |
|---|---|
| **v0.3** | Multiple account creation and account selection |
| **v0.5** | Improved input validation, error handling and code structure |
| **v0.8** | SQL database integration and persistent data storage |
| **v1.0** | Complete console-based finance manager |

### Future Development

- Web application using ASP.NET Core
- Frontend development with HTML, CSS and JavaScript
- Financial statistics and data visualizations
- Budget management
- Potential AI-powered features

## Getting Started

### Requirements

- .NET 9 SDK
- Visual Studio 2022 or another compatible C# IDE

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/jovi187/personal-finance-manager.git
   ```

2. Open the solution in Visual Studio 2022.
3. Build and run the application.

## Author

**Jonas Jovanovic**

Student developer interested in software development, business and technology.

---

*This project is actively developed as a long-term learning and software development project.*