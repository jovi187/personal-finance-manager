using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceManager
{
	internal class Konto
	{

			public string AccountName { get; set; }
			public double Balance { get; set; }

			public List<Transaction> Transactions { get; set; }
			public Konto(string accountName, double balance)
			{
				Transactions = new List<Transaction>();
				Transactions.Add(new Transaction("Initial Balance", balance));
				AccountName = accountName;
				Balance = balance;

			}
			public void deposit(double amount)
			{
				Balance += amount;
				Transactions.Add(new Transaction("Deposit", amount));

			}
			public void withdraw(double amount)
			{
				if (Balance >= amount)
				{
					Balance -= amount;
					Transactions.Add(new Transaction("Withdrawal", amount));
				}
				else
				{
					Console.WriteLine("Insufficient funds for withdrawal.");
				}

			}
			public void DisplayTransactions()
			{
				Console.WriteLine($"Transactions for {AccountName}:");
				foreach (Transaction transaction in Transactions)
				{
					Console.WriteLine($"Type: {transaction.Type}, Amount: {transaction.Amount:F2} €");
				}

			}
		}
}
