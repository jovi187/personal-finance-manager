using System;
using System.Collections.Generic;


namespace PersonalFinanceManager
{
	internal class Konto
	{

		public string AccountName { get; private set; }
		public double Balance { get; private set; }
		public int AccountID { get; set; }
		public int UserID { get; set; }

		public List<Transaction> Transactions { get; private set; }
		public Konto(int userID, string accountName, double balance)
		{ if (balance < 0)
			{ Console.WriteLine("Initial balance cannot be negative. Setting balance to 0.");
				balance = 0;
			}
			Transactions = new List<Transaction>();
			Transactions.Add(new Transaction("Initial Balance", balance));
			AccountName = accountName;
			Balance = balance;
		
			UserID = userID;

		}
		public void Deposit(double amount)
		{ if (amount <= 0)
			{
				Console.WriteLine("Deposit amount must be greater than zero.");
				return;
			}

			Balance += amount;
			Transactions.Add(new Transaction("Deposit", amount));


		}
		public bool Withdraw(double amount)
		{
			if (amount <= 0)
			{
				Console.WriteLine("Withdrawal amount must be greater than zero.");
				return false;
			}
			if (Balance < amount)
			{
				Console.WriteLine("Insufficient funds for withdrawal.");
				return false ;
			}

			Balance -= amount;
			Transactions.Add(new Transaction("Withdrawal", amount));
			return true;

		}
		public void DisplayTransactions()
		{
			Console.WriteLine($"Transactions for {AccountName}:");
			foreach (Transaction transaction in Transactions)
			{
				Console.WriteLine($"Type: {transaction.Type}, Amount: {transaction.Amount:F2} €");
			}

		}
		
	public void RenameAccount(string newAccountName)
		{ 
			if (string.IsNullOrWhiteSpace(newAccountName))
			{
				Console.WriteLine("Account name cannot be empty.");
				return;
			}
			AccountName = newAccountName;
			Console.WriteLine($"Account renamed to: {AccountName}");
		}
	}
}
