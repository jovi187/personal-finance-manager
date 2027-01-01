
using Microsoft.Data.Sqlite;
using PersonalFinanceManager;
using System;
using System.Data;
string connectionString = @"Data Source=C:\Users\jonas\source\repos\personal-finance-manager\finance.db";
SqliteConnection connection = new SqliteConnection(connectionString);
try
{
	connection.Open();
}
catch (Exception ex)
{
	Console.WriteLine("Database connection failed!");
	Console.WriteLine(ex.Message);
	Environment.Exit(1);
}
Console.WriteLine(connection.DataSource);








Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Personal Finance Manager ===");

Console.Write("Email: ");
string email = Console.ReadLine()!;

SqliteCommand searchCommand = connection.CreateCommand();
searchCommand.CommandText = "SELECT * FROM Users WHERE Email = $email;";
searchCommand.Parameters.AddWithValue("$email", email);

SqliteDataReader reader = searchCommand.ExecuteReader();

bool userExists = reader.Read();

User user1;

if (userExists)
{
	int userID = Convert.ToInt32(reader["UserID"]);
	string firstName = reader["FirstName"].ToString()!;
	string lastName = reader["LastName"].ToString()!;
	string address = reader["Address"].ToString()!;

	user1 = new User(userID, email, firstName, lastName, address);

	Console.WriteLine($"Welcome back, {firstName}!");
}
else
{
	string firstName;
	string lastName;
	string address;

	reader.Close();

	Console.Write("First name: ");
	firstName = Console.ReadLine()!;

	Console.Write("Last name: ");
	lastName = Console.ReadLine()!;

	Console.Write("Address: ");
	address = Console.ReadLine()!;

	string sql = @"
        INSERT INTO Users (FirstName, LastName, Email, Address)
        VALUES ($firstName, $lastName, $email, $address);";

	SqliteCommand command = connection.CreateCommand();
	command.CommandText = sql;
	command.Parameters.AddWithValue("$firstName", firstName);
	command.Parameters.AddWithValue("$lastName", lastName);
	command.Parameters.AddWithValue("$email", email);
	command.Parameters.AddWithValue("$address", address);

	command.ExecuteNonQuery();

	SqliteCommand idCommand = connection.CreateCommand();
	idCommand.CommandText = "SELECT last_insert_rowid();";

	long newUserID = (long)idCommand.ExecuteScalar()!;

	user1 = new User((int)newUserID, email, firstName, lastName, address);

	Console.WriteLine($"Welcome, {firstName}!");
}

reader.Close();
SqliteCommand accountCommand = connection.CreateCommand();
accountCommand.CommandText = "SELECT * FROM Accounts WHERE UserID = $userID;";
accountCommand.Parameters.AddWithValue("$userID", user1.UserID);

SqliteDataReader accountReader = accountCommand.ExecuteReader();

while (accountReader.Read())
{
	int accountID = Convert.ToInt32(accountReader["AccountID"]);
	string accountName = accountReader["AccountName"].ToString()!;
	double balance = Convert.ToDouble(accountReader["Balance"]);

	Konto konto = new Konto(user1.UserID, accountName, balance);
	konto.AccountID = accountID;

	user1.Accounts.Add(konto);
}

accountReader.Close();

foreach (Konto konto in user1.Accounts)
{
	konto.Transactions.Clear();

	SqliteCommand txCommand = connection.CreateCommand();
	txCommand.CommandText = "SELECT * FROM Transactions WHERE AccountID = $accountID;";
	txCommand.Parameters.AddWithValue("$accountID", konto.AccountID);

	SqliteDataReader txReader = txCommand.ExecuteReader();

	while (txReader.Read())
	{
		string type = txReader["Type"].ToString()!;
		double amount = Convert.ToDouble(txReader["Amount"]);

		konto.Transactions.Add(new Transaction(type, amount));
	}

	txReader.Close();
}

// Create accounts at startup
if (user1.Accounts.Count == 0)
{
	Console.WriteLine("You don't have any accounts yet.");
	CreateAccount(user1, connection);
}

// Display created accounts
Console.WriteLine("\n=== Created Accounts ===");

int counter = 1;

foreach (Konto konto in user1.Accounts)
{
	Console.WriteLine($"{counter}. {konto.AccountName}: {konto.Balance:F2} €");
	counter++;
}

Console.WriteLine($"Total accounts: {user1.Accounts.Count}");

// Select account
Konto selectedAccount = null!;

while (true)
{
	Console.Write("Select an account by number: ");

	if (int.TryParse(Console.ReadLine(), out int selectedAccountNumber)
		&& selectedAccountNumber > 0
		&& selectedAccountNumber <= user1.Accounts.Count)
	{
		selectedAccount = user1.Accounts[selectedAccountNumber - 1];
		break;
	}

	Console.WriteLine("Please enter a valid account number.");
}

bool running = true;

while (running)
{
	Console.WriteLine("\n=== Main Menu ===");
	Console.WriteLine("1. Deposit");
	Console.WriteLine("2. Withdraw");
	Console.WriteLine("3. Display balance");
	Console.WriteLine("4. Transaction history");
	Console.WriteLine("5. Switch account");
	Console.WriteLine("6. Create new account");
	Console.WriteLine("7. Change account name");
	Console.WriteLine("8. Delete account");
	Console.WriteLine("9. Exit");

	Console.Write("Choose an option: ");
	string choice = Console.ReadLine()!;

	switch (choice)
	{
		case "1":
			Deposit(selectedAccount, connection);
			break;

		case "2":
			Withdraw(selectedAccount, connection);
			break;

		case "3":
			Console.WriteLine($"Current balance: {selectedAccount.Balance:F2} €");
			break;

		case "4":
			selectedAccount.DisplayTransactions();
			break;

		case "5":
			selectedAccount = SwitchAccounts(user1);
			break;

		case "6":
			CreateAccount(user1, connection);
			break;

		case "7":
			Console.Write("Enter new account name: ");
			string newAccountName = Console.ReadLine()!;

			if (!string.IsNullOrWhiteSpace(newAccountName))
			{
				selectedAccount.RenameAccount(newAccountName);

				string updateNameSql = @"
            UPDATE Accounts
            SET AccountName = $accountName
            WHERE AccountID = $accountID;";

				SqliteCommand updateNameCommand = connection.CreateCommand();
				updateNameCommand.CommandText = updateNameSql;
				updateNameCommand.Parameters.AddWithValue("$accountName", newAccountName);
				updateNameCommand.Parameters.AddWithValue("$accountID", selectedAccount.AccountID);
				updateNameCommand.ExecuteNonQuery();
			}
			else
			{
				Console.WriteLine("Account name cannot be empty.");
			}
			break;


		case "8":
			selectedAccount = DeleteAccount(user1, selectedAccount, connection);
			break;
		case "9":
			running = false;
			Console.WriteLine("Goodbye!");
			break;

		default:
			Console.WriteLine("Invalid option. Please try again.");
			break;
	}
}

// Account creation method
static void CreateAccount(User user, SqliteConnection connection)
{
	string accountName;
	double balance;

	while (true)
	{
		Console.Write("Account name: ");
		accountName = Console.ReadLine()!;

		if (!string.IsNullOrWhiteSpace(accountName))
			break;

		Console.WriteLine("Account name cannot be empty.");
	}

	while (true)
	{
		Console.Write("Starting balance: ");

		if (double.TryParse(Console.ReadLine(), out balance) && balance >= 0)
			break;

		Console.WriteLine("Please enter a valid positive amount.");
	}

	Konto kontonew = new Konto(user.UserID, accountName, balance);

	string sql = @"
        INSERT INTO Accounts (UserID, AccountName, Balance)
        VALUES ($userID, $accountName, $balance);";

	SqliteCommand command = connection.CreateCommand();
	command.CommandText = sql;
	command.Parameters.AddWithValue("$userID", user.UserID);
	command.Parameters.AddWithValue("$accountName", accountName);
	command.Parameters.AddWithValue("$balance", balance);

	command.ExecuteNonQuery();
	SqliteCommand idCommand = connection.CreateCommand();
	idCommand.CommandText = "SELECT last_insert_rowid();";
	long newAccountID = (long)idCommand.ExecuteScalar()!;

	kontonew.AccountID = (int)newAccountID;

	// Startguthaben ebenfalls in Transactions speichern
	string txSql = @"
        INSERT INTO Transactions (AccountID, Type, Amount)
        VALUES ($accountID, $type, $amount);";

	SqliteCommand txCommand = connection.CreateCommand();
	txCommand.CommandText = txSql;
	txCommand.Parameters.AddWithValue("$accountID", kontonew.AccountID);
	txCommand.Parameters.AddWithValue("$type", "Initial Balance");
	txCommand.Parameters.AddWithValue("$amount", balance);
	txCommand.ExecuteNonQuery();

	user.Accounts.Add(kontonew);

	Console.WriteLine($"Account '{kontonew.AccountName}' successfully created!");
}




static void Deposit(Konto selectedAccount, SqliteConnection connection)
{
	double depositAmount;

	while (true)
	{
		Console.Write("Amount to deposit: ");

		if (double.TryParse(Console.ReadLine(), out depositAmount) && depositAmount > 0)
		{
			selectedAccount.Deposit(depositAmount);

			// 1. Transaktion speichern
			string insertSql = @"
                INSERT INTO Transactions (AccountID, Type, Amount)
                VALUES ($accountID, $type, $amount);";

			SqliteCommand insertCommand = connection.CreateCommand();
			insertCommand.CommandText = insertSql;
			insertCommand.Parameters.AddWithValue("$accountID", selectedAccount.AccountID);
			insertCommand.Parameters.AddWithValue("$type", "Deposit");
			insertCommand.Parameters.AddWithValue("$amount", depositAmount);
			insertCommand.ExecuteNonQuery();

			// 2. Kontostand aktualisieren
			string updateSql = @"
                UPDATE Accounts
                SET Balance = $balance
                WHERE AccountID = $accountID;";

			SqliteCommand updateCommand = connection.CreateCommand();
			updateCommand.CommandText = updateSql;
			updateCommand.Parameters.AddWithValue("$balance", selectedAccount.Balance);
			updateCommand.Parameters.AddWithValue("$accountID", selectedAccount.AccountID);
			updateCommand.ExecuteNonQuery();

			Console.WriteLine($"New balance: {selectedAccount.Balance:F2} €");
			break;
		}

		Console.WriteLine("Please enter a valid amount.");
	}
}

static void Withdraw(Konto selectedAccount, SqliteConnection connection)
{
	double withdrawAmount;

	while (true)
	{
		Console.Write("Amount to withdraw: ");

		if (double.TryParse(Console.ReadLine(), out withdrawAmount) && withdrawAmount > 0)
		{
			if (selectedAccount.Withdraw(withdrawAmount))
			{
				// 1. Transaktion speichern
				string insertSql = @"
                    INSERT INTO Transactions (AccountID, Type, Amount)
                    VALUES ($accountID, $type, $amount);";

				SqliteCommand insertCommand = connection.CreateCommand();
				insertCommand.CommandText = insertSql;
				insertCommand.Parameters.AddWithValue("$accountID", selectedAccount.AccountID);
				insertCommand.Parameters.AddWithValue("$type", "Withdrawal");
				insertCommand.Parameters.AddWithValue("$amount", withdrawAmount);
				insertCommand.ExecuteNonQuery();

				// 2. Kontostand aktualisieren
				string updateSql = @"
                    UPDATE Accounts
                    SET Balance = $balance
                    WHERE AccountID = $accountID;";

				SqliteCommand updateCommand = connection.CreateCommand();
				updateCommand.CommandText = updateSql;
				updateCommand.Parameters.AddWithValue("$balance", selectedAccount.Balance);
				updateCommand.Parameters.AddWithValue("$accountID", selectedAccount.AccountID);
				updateCommand.ExecuteNonQuery();

				Console.WriteLine($"New balance: {selectedAccount.Balance:F2} €");
			}
			break;
		}

		Console.WriteLine("Please enter a valid amount.");
	}
}
static Konto SwitchAccounts(User user )
{  if (user.Accounts.Count == 1) 	{
		Console.WriteLine("You only have one account. Cannot switch.");
		return user.Accounts[0];
	}
	int counter = 1;
	Console.WriteLine("\n=== Switch Account ===");
	foreach (Konto konto in user.Accounts)
	{
		Console.WriteLine($"{counter}. {konto.AccountName}: {konto.Balance:F2} €");
		counter++;
	}
	while (true)
	{
		Console.Write("Select an account by number: ");
		if (int.TryParse(Console.ReadLine(), out int selectedAccountNumber)
			&& selectedAccountNumber > 0
			&& selectedAccountNumber <= user.Accounts.Count)
		{
			Konto selectedAccount = user.Accounts[selectedAccountNumber - 1];
			Console.WriteLine($"Switched to account: {selectedAccount.AccountName}");
			return selectedAccount;
		}
		Console.WriteLine("Please enter a valid account number.");
	}
}


static Konto DeleteAccount(User user, Konto selectedAccount, SqliteConnection connection)
{
	if (user.Accounts.Count == 1)
	{
		Console.WriteLine("You cannot delete the only account.");
		return selectedAccount;
	}

	Console.WriteLine($"Are you sure you want to delete the account '{selectedAccount.AccountName}'? (Y/N)");
	string confirmation = Console.ReadLine()!.Trim().ToUpper();

	if (confirmation == "Y")
	{
		// 1. Zuerst alle Transaktionen dieses Kontos löschen
		string deleteTransactionsSql = @"
            DELETE FROM Transactions
            WHERE AccountID = $accountID;";

		SqliteCommand deleteTransactionsCommand = connection.CreateCommand();
		deleteTransactionsCommand.CommandText = deleteTransactionsSql;
		deleteTransactionsCommand.Parameters.AddWithValue("$accountID", selectedAccount.AccountID);
		deleteTransactionsCommand.ExecuteNonQuery();

		// 2. Danach das Konto selbst löschen
		string deleteAccountSql = @"
            DELETE FROM Accounts
            WHERE AccountID = $accountID;";

		SqliteCommand deleteAccountCommand = connection.CreateCommand();
		deleteAccountCommand.CommandText = deleteAccountSql;
		deleteAccountCommand.Parameters.AddWithValue("$accountID", selectedAccount.AccountID);
		deleteAccountCommand.ExecuteNonQuery();

		// 3. Konto auch aus dem Arbeitsspeicher entfernen
		user.Accounts.Remove(selectedAccount);
		Konto newSelectedAccount = user.Accounts[0];
		Console.WriteLine("Account deleted successfully.");
		return newSelectedAccount;
	}
	else if (confirmation == "N")
	{
		Console.WriteLine("Account deletion canceled.");
		return selectedAccount;
	}
	else
	{
		Console.WriteLine("Invalid input. Account deletion canceled.");
		return selectedAccount;
	}
}


