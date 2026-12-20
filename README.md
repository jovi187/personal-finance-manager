# Personal Finance Manager

A personal finance management application built with C# and .NET 9.

The goal of this project is to develop a structured finance management application while continuously improving my programming skills.

![C#](https://img.shields.io/badge/Language-C%23-239120)
![.NET](https://img.shields.io/badge/Framework-.NET%209-512BD4)
![Version](https://img.shields.io/badge/Version-0.5-blue)
![Status](https://img.shields.io/badge/Status-In%20Development-orange)

## Overview

The Personal Finance Manager is a console-based application that allows users to manage multiple bank accounts and track their transactions.

The project is being developed step by step, starting with a basic C# console application and gradually expanding towards a complete financial management system.

## Current Features

- User profile creation
- Creation of multiple bank accounts
- Account overview with balances
- Selection of an account
- Switching between accounts during runtime
- Creating new accounts during runtime
- Renaming existing accounts
- Deleting accounts during runtime
- Protection against deleting the last remaining account
- Deposits and withdrawals
- Balance tracking
- Transaction history
- Input validation
- Improved code structure and class organization
- Better encapsulation through controlled property access
- Improved separation of account logic and user interaction

## Current Version

**v0.5 – SQLite Setup and Database Creation**

This version focuses on setting up a SQLite database and preparing its structure for future integration with the C# application.

Completed tasks include:

- Created a SQLite database using DB Browser for SQLite
- Created the `Users`, `Accounts` and `Transactions` tables
- Defined primary keys and foreign key relationships
- Added sample users, accounts and transactions
- Added the `UserID` relationship between users and accounts
- Added an optional `Address` column to the `Users` table
- Tested SQL queries, including JOIN operations
- Verified the relationships between all three tables

The C# application has not yet been connected to the database. This is planned for v0.6.

## Technologies

- C#
- .NET 9
- SQL
- SQLite
- Visual Studio 2022
- DB Browser for SQLite
- Git and GitHub

## Project Structure

| File / Folder | Description |
|---|---|
| `Program.cs` | Main application flow, menu and user interaction |
| `User.cs` | User information and account collection |
| `Konto.cs` | Account logic, balance management and transaction handling |
| `Transaction.cs` | Transaction structure and data |
| `SQL-Basics.md` | SQL fundamentals learned during version 0.4 |
| `Data/finance.db` | SQLite database containing users, accounts and transactions |

## Roadmap

| Version | Planned Features |
|---|---|
| v0.1–v0.3 | <s>Initial application, account management and code improvements</s> |
| v0.4 | <s>SQL fundamentals</s> |
| v0.5 | <s>SQLite setup and database creation</s> |
| v0.6 | Connect C# application with SQLite |
| v0.7 | Store and retrieve transactions |
| v0.8 | Extended database operations and relationships |
| v0.9 | Error handling, testing and improvements |
| v1.0 | Complete C# console application with SQL database integration |
| v2.0 | Transformation into a web application |
| v3.0 | Advanced finance features: categories, statistics, charts, budgets and dashboard |
| v4.0 | Python and AI integration for automated categorization and financial analysis, including migration to a server-based SQL database for multi-user access |

## Getting Started

### Requirements

- .NET 9 SDK
- Visual Studio 2022 or another compatible IDE

### Installation

Clone the repository:

```bash
git clone https://github.com/jovi187/personal-finance-manager.git
```

Open the project in Visual Studio and run the application.

## Project Goals

This project serves as a long-term learning and development project.

The main goals are to:

- Improve C# programming skills
- Learn SQL and database integration
- Gain experience with software architecture
- Develop a complete financial management application
- Gradually expand the application with more advanced features
- Understand and implement AI integration using Python

## Author

Student developer working on improving programming skills through practical software development.

---

**Project status:** Actively developed.