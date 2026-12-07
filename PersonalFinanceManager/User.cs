using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceManager
{
	internal class User
	{
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string Address { get; set; }

		public List<Konto> Accounts { get; set; }






		public User(string firstName, string lastName, string address)
		{
			FirstName = firstName;
			LastName = lastName;
			Address = address;
			Accounts = new List<Konto>();

		}

		public void DisplayUserInfo()
		{
			Console.WriteLine($"Name: {FirstName} {LastName}");
			Console.WriteLine($"Address: {Address}");
		}
		public void DisplayAccounts()
		{
			Console.WriteLine("Accounts:");
			foreach (Konto account in Accounts)
			{
				Console.WriteLine($"Account Name: {account.AccountName}, Balance: {account.Balance:F2} €"); // Was macht :F2?Es sorgt dafür, dass immer genau zwei Nachkommastellen angezeigt werden.
			}
		}
	}
		internal class Konto
		{
			public string AccountName { get; set; }
			public double Balance { get; set; }
			public Konto(string accountName, double balance)
			{
				AccountName = accountName;
				Balance = balance;
			}
			public void deposit(double amount)
			{
				Balance += amount;
			}
			public void withdraw(double amount)
			{
				if (Balance >= amount)
				{
					Balance -= amount;
				}
				else
				{
					Console.WriteLine("Insufficient funds for withdrawal.");
				}

			}

		}
	
}
