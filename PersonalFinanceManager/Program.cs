
using PersonalFinanceManager;

Console.WriteLine("=== Personal Finance Manager ===");

string firstName;

while (true)
{
	Console.Write("Vorname: ");
	firstName = Console.ReadLine();

	if (!string.IsNullOrWhiteSpace(firstName))
	{
		break;
	}

	Console.WriteLine("Bitte gib einen Vornamen ein!");
}

string lastName;

while (true)
{
	Console.Write("Nachname: ");
	lastName = Console.ReadLine();

	if (!string.IsNullOrWhiteSpace(lastName))
	{
		break;
	}

	Console.WriteLine("Bitte gib einen Nachnamen ein!");
}

string address;

while (true)
{
	Console.Write("Adresse: ");
	address = Console.ReadLine();

	if (!string.IsNullOrWhiteSpace(address))
	{
		break;
	}

	Console.WriteLine("Bitte gib eine Adresse ein!");
}

string accountName;

while (true)
{
	Console.Write("Wie soll dein Konto heißen? ");
	accountName = Console.ReadLine();

	if (!string.IsNullOrWhiteSpace(accountName))
	{
		break;
	}

	Console.WriteLine("Bitte gib einen Kontonamen ein!");
}

double balance;

while (true)
{
	Console.Write("Wie hoch ist dein Startkontostand? ");

	if (double.TryParse(Console.ReadLine(), out balance) && balance >= 0)
	{
		break;
	}

	Console.WriteLine("Ungültiger Betrag! Bitte erneut versuchen.");
}

User user1 = new User(firstName, lastName, address);

Console.WriteLine("\nBenutzer erfolgreich erstellt!");
user1.DisplayUserInfo();

Konto konto1 = new Konto(accountName, balance);
user1.Accounts.Add(konto1);

bool running = true;

while (running)
{
	Console.WriteLine("\n=== PERSONAL FINANCE MANAGER ===");
	Console.WriteLine("1. Geld einzahlen");
	Console.WriteLine("2. Geld abheben");
	Console.WriteLine("3. Kontostand anzeigen");
	Console.WriteLine("4. Programm beenden");

	Console.Write("\nDeine Auswahl: ");
	string choice = Console.ReadLine();

	switch (choice)
	{
		case "1":
			Console.Write("Wie viel möchtest du einzahlen? ");

			double depositAmount;

			if (double.TryParse(Console.ReadLine(), out depositAmount) && depositAmount > 0)
			{
				konto1.deposit(depositAmount);
				Console.WriteLine("Einzahlung erfolgreich!");
				Console.WriteLine($"Neuer Kontostand: {konto1.Balance:F2} €");
			}
			else
			{
				Console.WriteLine("Ungültiger Betrag!");
			}

			break;

		case "2":
			Console.Write("Wie viel möchtest du abheben? ");

			double withdrawAmount;

			if (double.TryParse(Console.ReadLine(), out withdrawAmount) && withdrawAmount > 0)
			{
				konto1.withdraw(withdrawAmount);
				Console.WriteLine($"Neuer Kontostand: {konto1.Balance:F2} €");
			}
			else
			{
				Console.WriteLine("Ungültiger Betrag!");
			}

			break;

		case "3":
			user1.DisplayAccounts();
			break;

		case "4":
			running = false;
			Console.WriteLine("Auf Wiedersehen!");
			break;

		default:
			Console.WriteLine("Ungültige Auswahl!");
			break;
	}
}
