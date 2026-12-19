
using PersonalFinanceManager;


Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Personal Finance Manager ===");

Console.Write("First name: ");
string firstName = Console.ReadLine()!;

Console.Write("Last name: ");
string lastName = Console.ReadLine()!;

Console.Write("Address: ");
string address = Console.ReadLine()!;

User user1 = new User(firstName, lastName, address);
Konto konto1 = null!;

while (true)
{
	Console.Write("Account name: ");
	string accountName = Console.ReadLine();

	double balance;

	while (true)
	{
		Console.Write("Starting balance: ");

		if (double.TryParse(Console.ReadLine(), out balance) && balance >= 0)
		{
			break;
		}

		Console.WriteLine("Please enter a valid positive amount.");
	}

	konto1 = new Konto(accountName, balance);
	user1.Accounts.Add(konto1);

	string choice1;

	while (true)
	{
		Console.Write("Create another account? (Y/N): ");
		choice1 = Console.ReadLine()!;
		choice1 = choice1.Trim(); // Remove leading and trailing whitespace
		choice1 = choice1.ToUpper(); // Convert to uppercase for easier comparison
		if (choice1 == "Y" || choice1 == "N")
		{
			break;
		}

		Console.WriteLine("Please enter Y or N.");
	}

	if (choice1 == "N" )
	{
		break;
	}
}
Console.WriteLine("\n=== Created Accounts ===");
int counter = 1;
foreach (Konto konto in user1.Accounts)
{
	Console.WriteLine($"{counter}. {konto.AccountName}: {konto.Balance:F2} €");
	counter++;
}

Console.WriteLine($"Total accounts: {user1.Accounts.Count}");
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
	Console.WriteLine("8.Delete account");
	Console.WriteLine("9. Exit");

	Console.Write("Choose an option: ");
	string choice = Console.ReadLine();

	switch (choice)
	{
		case "1":
			double depositAmount;

			while (true)
			{
				Console.Write("Amount to deposit: ");

				if (double.TryParse(Console.ReadLine(), out depositAmount) && depositAmount > 0)
				{
					selectedAccount.deposit(depositAmount);
					Console.WriteLine($"New balance: {selectedAccount.Balance:F2} €");
					break;
				}

				Console.WriteLine("Please enter a valid amount.");
			}
			break;

		case "2":
			double withdrawAmount;

			while (true)
			{
				Console.Write("Amount to withdraw: ");

				if (double.TryParse(Console.ReadLine(), out withdrawAmount) && withdrawAmount > 0)
				{
					selectedAccount.withdraw(withdrawAmount);
					Console.WriteLine($"New balance: {selectedAccount.Balance:F2} €");
					break;
				}

				Console.WriteLine("Please enter a valid amount.");
			}
			break;

		case "3":
			Console.WriteLine($"Current balance: {selectedAccount.Balance:F2} €");
			break;

		case "4":
			selectedAccount.DisplayTransactions();
			break;
		case "5":
			int counter2 = 1;
			Console.WriteLine("\n=== Switch Account ===");
			foreach (Konto konto in user1.Accounts)
			{
				Console.WriteLine($"{counter2}. {konto.AccountName}: {konto.Balance:F2} €");
				counter2++;

			}
			while (true)
			{ Console.Write("Select an account by number : ");
				if (int.TryParse(Console.ReadLine(), out int selectedAccountNumber)
					&& selectedAccountNumber > 0
					&& selectedAccountNumber <= user1.Accounts.Count)
				{
					selectedAccount = user1.Accounts[selectedAccountNumber - 1];
					Console.WriteLine($"Switched to account: {selectedAccount.AccountName}");
					break;
				}
				Console.WriteLine("Please enter a valid account number.");
			}

			break;

		case "6":

			Console.Write("Account name: ");
			string accountName = Console.ReadLine();
			double balance;
			while (true)
			{
				Console.Write("Starting balance: ");

				if (double.TryParse(Console.ReadLine(), out balance) && balance >= 0)
				{
					break;
				}

				Console.WriteLine("Please enter a valid positive amount.");
			}
			Konto kontonew = new Konto(accountName, balance);
			user1.Accounts.Add(kontonew);
			Console.WriteLine($"Account '{kontonew.AccountName}' successfully created!");
			break;
		case "7":
			while (true)
			{
				Console.Write("What`s the new account name?");
				string newname = Console.ReadLine();
				if (!string.IsNullOrWhiteSpace(newname))
				{
					selectedAccount.AccountName = newname;
					Console.WriteLine($"Account name changed to: {selectedAccount.AccountName}");
					break;
				}
				else
				{
					Console.WriteLine("Please enter a valid account name.");
				}
			}
	
			break;
		case "8":
			if (user1.Accounts.Count == 1)
			{
				Console.WriteLine("You cannot delete the only account.");
				break;
			}
			Console.WriteLine($"Are you sure you want to delete the account '{selectedAccount.AccountName}'? (Y/N)");
			string confirmation = Console.ReadLine()!;
			confirmation = confirmation.Trim().ToUpper();
			if (confirmation == "Y")
			{
				user1.Accounts.Remove(selectedAccount);
				selectedAccount = user1.Accounts[0]; // Switch to the first account after deletion
				Console.WriteLine("Account deleted successfully.");
			}
			else if (confirmation == "N")
			{
				Console.WriteLine("Account deletion canceled.");

			}
			else
			{
				Console.WriteLine("Invalid input. Account deletion canceled.");
			}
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