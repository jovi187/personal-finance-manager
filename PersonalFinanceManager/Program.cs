
using Microsoft.Data.Sqlite;
using PersonalFinanceManager;
using System;
using System.Data;

string connectionString = @"Data Source=C:\Users\jonas\source\repos\personal-finance-manager\finance.db";
using (SqliteConnection connection = new SqliteConnection(connectionString))
{
	try
	{
		connection.Open();
	}
	catch (Exception ex)
	{
		Console.WriteLine("Database connection failed!");
		Console.WriteLine(ex.Message);
		return;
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

	if (user1.Accounts.Count == 0)
	{
		Console.WriteLine("You don't have any accounts yet.");
		Console.WriteLine("1. Create account");
		Console.WriteLine("2. Exit");

		Console.Write("Choose an option: ");
		string choice = Console.ReadLine()!;

		if (choice == "1")
		{
			CreateAccount(user1, connection);
		}
		else
		{
			Console.WriteLine("Goodbye!");
			return;
		}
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
			SqliteTransaction? transaction = null;
			try
			{
				transaction = connection.BeginTransaction();

				double newBalance = selectedAccount.Balance + depositAmount;

				string insertSql = @"
                INSERT INTO Transactions (AccountID, Type, Amount)
                VALUES ($accountID, $type, $amount);";

				SqliteCommand insertCommand = connection.CreateCommand();
				insertCommand.CommandText = insertSql;
				insertCommand.Transaction = transaction;
				insertCommand.Parameters.AddWithValue("$accountID", selectedAccount.AccountID);
				insertCommand.Parameters.AddWithValue("$type", "Deposit");
				insertCommand.Parameters.AddWithValue("$amount", depositAmount);
				insertCommand.ExecuteNonQuery();

				string updateSql = @"
                UPDATE Accounts
                SET Balance = $balance
                WHERE AccountID = $accountID;";

				SqliteCommand updateCommand = connection.CreateCommand();
				updateCommand.CommandText = updateSql;
				updateCommand.Transaction = transaction;
				updateCommand.Parameters.AddWithValue("$balance", newBalance);
				updateCommand.Parameters.AddWithValue("$accountID", selectedAccount.AccountID);
				updateCommand.ExecuteNonQuery();

				transaction.Commit();
				selectedAccount.Deposit(depositAmount);

				Console.WriteLine($"New balance: {selectedAccount.Balance:F2} €");
				break;
			}
			catch (Exception ex)
			{
				transaction?.Rollback();
				Console.WriteLine("An error occurred during the deposit process.");
				Console.WriteLine(ex.Message);
				break;
			}
			finally
			{
				transaction?.Dispose();
			}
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
			if (withdrawAmount > selectedAccount.Balance)
			{
				Console.WriteLine("Insufficient funds.");
				continue;
			}

			SqliteTransaction? transaction = null;
			try
			{
				transaction = connection.BeginTransaction();

				double newBalance = selectedAccount.Balance - withdrawAmount;

				string insertSql = @"
                    INSERT INTO Transactions (AccountID, Type, Amount)
                    VALUES ($accountID, $type, $amount);";

				SqliteCommand insertCommand = connection.CreateCommand();
				insertCommand.CommandText = insertSql;
				insertCommand.Transaction = transaction;
				insertCommand.Parameters.AddWithValue("$accountID", selectedAccount.AccountID);
				insertCommand.Parameters.AddWithValue("$type", "Withdrawal");
				insertCommand.Parameters.AddWithValue("$amount", withdrawAmount);
				insertCommand.ExecuteNonQuery();

				string updateSql = @"
                    UPDATE Accounts
                    SET Balance = $balance
                    WHERE AccountID = $accountID;";

				SqliteCommand updateCommand = connection.CreateCommand();
				updateCommand.CommandText = updateSql;
				updateCommand.Transaction = transaction;
				updateCommand.Parameters.AddWithValue("$balance", newBalance);
				updateCommand.Parameters.AddWithValue("$accountID", selectedAccount.AccountID);
				updateCommand.ExecuteNonQuery();

				transaction.Commit();
				selectedAccount.Withdraw(withdrawAmount);

				Console.WriteLine($"New balance: {selectedAccount.Balance:F2} €");
				break;
			}
			catch (Exception ex)
			{
				transaction?.Rollback();
				Console.WriteLine("An error occurred during the withdrawal process.");
				Console.WriteLine(ex.Message);
				break;
			}
			finally
			{
				transaction?.Dispose();
			}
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
		SqliteTransaction? transaction = null;
		try
		{
			transaction = connection.BeginTransaction();

			string deleteTransactionsSql = @"
            DELETE FROM Transactions
            WHERE AccountID = $accountID;";

			SqliteCommand deleteTransactionsCommand = connection.CreateCommand();
			deleteTransactionsCommand.CommandText = deleteTransactionsSql;
			deleteTransactionsCommand.Transaction = transaction;
			deleteTransactionsCommand.Parameters.AddWithValue("$accountID", selectedAccount.AccountID);
			deleteTransactionsCommand.ExecuteNonQuery();

			string deleteAccountSql = @"
            DELETE FROM Accounts
            WHERE AccountID = $accountID;";

			SqliteCommand deleteAccountCommand = connection.CreateCommand();
			deleteAccountCommand.CommandText = deleteAccountSql;
			deleteAccountCommand.Transaction = transaction;
			deleteAccountCommand.Parameters.AddWithValue("$accountID", selectedAccount.AccountID);
			deleteAccountCommand.ExecuteNonQuery();

			transaction.Commit();
		}
		catch (Exception ex)
		{
			transaction?.Rollback();
			Console.WriteLine("An error occurred during the delete process.");
			Console.WriteLine(ex.Message);
			return selectedAccount;
		}
		finally
		{
			transaction?.Dispose();
		}

		int index = user.Accounts.IndexOf(selectedAccount);
		user.Accounts.Remove(selectedAccount);
		if (index >= user.Accounts.Count) index = user.Accounts.Count - 1;
		Konto newSelectedAccount = user.Accounts[index];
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

