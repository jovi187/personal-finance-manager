# SQL Basics – Version 0.4

## 1. SQL Fundamentals

SQL (Structured Query Language) is used to communicate with relational databases.

## 2. Basic SQL Commands

| Command | Purpose |
|---|---|
| SELECT | Retrieve data |
| INSERT | Add new records |
| UPDATE | Modify existing records |
| DELETE | Delete records |
| CREATE TABLE | Create a new table |

## 3. Filtering and Sorting

- `WHERE` – Filters individual records.
- `AND` / `OR` – Combines conditions.
- `ORDER BY` – Sorts query results.
- `ASC` – Ascending order.
- `DESC` – Descending order.

## 4. Database Relationships

- `PRIMARY KEY` – Uniquely identifies a record.
- `FOREIGN KEY` – References a key in another table.
- `JOIN` – Combines data from multiple tables.
- `LEFT JOIN` – Keeps all records from the left table.

## 5. Aggregate Functions

| Function | Purpose |
|---|---|
| SUM() | Calculates a sum |
| COUNT() | Counts records |
| AVG() | Calculates an average |
| MIN() | Finds the minimum |
| MAX() | Finds the maximum |

- `GROUP BY` – Groups records.
- `HAVING` – Filters groups after aggregation.

## 6. SQLite Basics

- SQLite stores a database in a local file.
- `INTEGER`, `REAL`, `TEXT`, `BLOB` and `NUMERIC` are common SQLite data types.
- `NOT NULL` prevents missing values.
- `INTEGER PRIMARY KEY` can automatically generate IDs.

## 7. Project Goal

The next step is to use SQLite in the Personal Finance Manager and connect the database to the C# application.

**Version 0.4 – SQL Fundamentals completed.**