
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

Console.Write("Account name: ");
string accountName = Console.ReadLine()!;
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

Konto konto1 = new Konto(accountName, balance);
user1.Accounts.Add(konto1);

bool running = true;

while (running)
{
	Console.WriteLine("\n=== Main Menu ===");
	Console.WriteLine("1. Deposit");
	Console.WriteLine("2. Withdraw");
	Console.WriteLine("3. Display balance");
	Console.WriteLine("4. Transaction history");
	Console.WriteLine("5. Exit");

	Console.Write("Choose an option: ");
	string choice = Console.ReadLine()!;

	switch (choice)
	{
		case "1":
			double depositAmount;

			while (true)
			{
				Console.Write("Amount to deposit: ");

				if (double.TryParse(Console.ReadLine(), out depositAmount) && depositAmount > 0)
				{
					konto1.deposit(depositAmount);
					Console.WriteLine($"New balance: {konto1.Balance:F2} €");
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
					konto1.withdraw(withdrawAmount);
					Console.WriteLine($"New balance: {konto1.Balance:F2} €");
					break;
				}

				Console.WriteLine("Please enter a valid amount.");
			}
			break;

		case "3":
			Console.WriteLine($"Current balance: {konto1.Balance:F2} €");
			break;

		case "4":
			konto1.DisplayTransactions();
			break;

		case "5":
			running = false;
			Console.WriteLine("Goodbye!");
			break;

		default:
			Console.WriteLine("Invalid option. Please try again.");
			break;
	}
}