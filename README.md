# Personal Finance Manager

A personal finance management application built with C# and .NET 9.

The goal of this project is to develop a structured finance management application while continuously improving my programming skills.

![C#](https://img.shields.io/badge/Language-C%23-239120)
![.NET](https://img.shields.io/badge/Framework-.NET%209-512BD4)
![Version](https://img.shields.io/badge/Version-0.4-blue)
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

**v0.4 – SQL Fundamentals**

This version focuses on learning the fundamentals of SQL as preparation for future database integration.

Topics covered include:

- SQL data types and table structures
- Primary keys and foreign keys
- SELECT, INSERT, UPDATE and DELETE
- Filtering with WHERE, AND and OR
- Sorting with ORDER BY
- JOIN and LEFT JOIN
- Aggregate functions such as SUM(), COUNT() and AVG()
- GROUP BY and HAVING
- SQLite fundamentals

The C# application itself remains unchanged in this version. The knowledge gained will be applied in the upcoming SQLite integration stages.

## Technologies

- C#
- .NET 9
- SQL fundamentals
- Visual Studio 2022
- Git and GitHub

## Project Structure

| File | Description |
|---|---|
| `Program.cs` | Main application flow, menu and user interaction |
| `User.cs` | User information and account collection |
| `Konto.cs` | Account logic, balance management and transaction handling |
| `Transaction.cs` | Transaction structure and data |
| `SQL-Basics.md` | SQL fundamentals learned during version 0.4 |

## Roadmap

| Version | Planned Features |
|---|---|
| v0.1–v0.3 | <s>Initial application, account management and code improvements</s> |
| v0.4 | <s>SQL fundamentals</s> |
| v0.5 | SQLite setup and database creation |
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