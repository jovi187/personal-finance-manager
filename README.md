# Personal Finance Manager

A personal finance management application built with C# and .NET 9.

The goal of this project is to develop a structured finance management application while continuously improving my programming skills.

![C#](https://img.shields.io/badge/Language-C%23-239120)
![.NET](https://img.shields.io/badge/Framework-.NET%209-512BD4)
![Version](https://img.shields.io/badge/Version-0.8-blue)
![Status](https://img.shields.io/badge/Status-In%20Development-orange)

## Overview

The Personal Finance Manager is a console-based application that allows users to manage multiple bank accounts and track their transactions.

The project is being developed step by step, starting with a basic C# console application and gradually expanding towards a complete financial management system.

## Current Features

- User login and registration stored in SQLite
- Creation of multiple bank accounts linked to the user
- Loading saved accounts and transactions on startup
- Account overview with balances
- Selection of an account
- Switching between accounts during runtime
- Creating new accounts during runtime (persisted in SQLite)
- Renaming existing accounts (persisted in SQLite)
- Deleting accounts during runtime including associated transactions
- Protection against deleting the last remaining account
- Deposits and withdrawals with insufficient funds check
- Persistent balance tracking and transaction history in SQLite
- Input validation
- Improved code structure and class organization
- Better encapsulation through controlled property access
- Improved separation of account logic and user interaction

## Current Version

**v0.8 – Extended Database Operations and Relationships**

This version connects the C# console application to the SQLite database and implements persistent storage (CRUD) for users, accounts and transactions (combining v0.6, v0.7 and v0.8).

Completed tasks include:

- Connected the C# application to `finance.db` using `Microsoft.Data.Sqlite`
- Implemented user login and registration using the `Users` table
- Loaded and saved bank accounts in the `Accounts` table with `UserID` relationships
- Stored deposits and successful withdrawals in the `Transactions` table linked via `AccountID`
- Updated `Konto.Withdraw()` to return a `bool` so failed withdrawals are not written to the database
- Loaded saved transaction history for each account on startup
- Implemented SQL `UPDATE` queries for account balances and renaming accounts
- Implemented SQL `DELETE` queries to remove accounts and their associated transactions

## Technologies

- C#
- .NET 9
- SQL
- SQLite (`Microsoft.Data.Sqlite`)
- Visual Studio 2022
- DB Browser for SQLite
- Git and GitHub

## Project Structure

| File / Folder | Description |
|---|---|
| `Program.cs` | Main application flow, menu, user interaction and SQLite database access |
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
| v0.6 | <s>Connect C# application with SQLite</s> |
| v0.7 | <s>Store and retrieve transactions</s> |
| v0.8 | <s>Extended database operations and relationships</s> |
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
git clone [https://github.com/jovi187/personal-finance-manager.git](https://github.com/jovi187/personal-finance-manager.git)
Open the project in Visual Studio and run the application.

Project Goals
This project serves as a long-term learning and development project.

The main goals are to:

Improve C# programming skills

Learn SQL and database integration

Gain experience with software architecture

Develop a complete financial management application

Gradually expand the application with more advanced features

Understand and implement AI integration using Python

Author
Student developer working on improving programming skills through practical software development.

Project status: Actively developed.