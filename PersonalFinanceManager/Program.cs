
using PersonalFinanceManager;
using System;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Personal Finance Manager ===");

Console.Write("First name: ");
string firstName = Console.ReadLine()!;

Console.Write("Last name: ");
string lastName = Console.ReadLine()!;

Console.Write("Address: ");
string address = Console.ReadLine()!;

User user1 = new User(firstName, lastName, address);

// Create accounts at startup
while (true)
{
	CreateAccount(user1);

	string choice1;

	while (true)
	{
		Console.Write("Create another account? (Y/N): ");
		choice1 = Console.ReadLine()!.Trim().ToUpper();

		if (choice1 == "Y" || choice1 == "N")
			break;

		Console.WriteLine("Please enter Y or N.");
	}

	if (choice1 == "N")
		break;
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
			Deposit(selectedAccount);
			break;

		case "2":
			Withdraw(selectedAccount);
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
			CreateAccount(user1);
			break;

		case "7":
			Console.Write("Enter new account name: ");
			string newAccountName = Console.ReadLine()!;
			selectedAccount.RenameAccount(newAccountName);
			break;
			

		case "8":
			selectedAccount = DeleteAccount(user1, selectedAccount);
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
static void CreateAccount(User user)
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

	Konto kontonew = new Konto(accountName, balance);
	user.Accounts.Add(kontonew);

	Console.WriteLine($"Account '{kontonew.AccountName}' successfully created!");
}
static void Deposit(Konto selectedAccount)
{
	double depositAmount;

	while (true)
	{
		Console.Write("Amount to deposit: ");

		if (double.TryParse(Console.ReadLine(), out depositAmount) && depositAmount > 0)
		{
			selectedAccount.Deposit(depositAmount);
			Console.WriteLine($"New balance: {selectedAccount.Balance:F2} €");
			break;
		}

		Console.WriteLine("Please enter a valid amount.");
	}
}
	static void Withdraw(Konto selectedAccount)
	{
		double withdrawAmount;

		while (true)
		{
			Console.Write("Amount to withdraw: ");

			if (double.TryParse(Console.ReadLine(), out withdrawAmount) && withdrawAmount > 0)
			{
				selectedAccount.Withdraw(withdrawAmount);
				Console.WriteLine($"New balance: {selectedAccount.Balance:F2} €");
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


static Konto DeleteAccount(User user, Konto selectedAccount)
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


