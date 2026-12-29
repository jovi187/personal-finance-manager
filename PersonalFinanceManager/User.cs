using System;
using System.Collections.Generic;


namespace PersonalFinanceManager
{
	internal class User
	{
		public int UserID { get; set; }
		public string Email { get; set; }
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string? Address { get; set; }

		public List<Konto> Accounts { get; private set; }






		public User(int userID, string email, string firstName, string lastName, string ?address)
		{
			FirstName = firstName;
			LastName = lastName;
			Address = address;
			Accounts = new List<Konto>();
			UserID = userID;
			Email = email;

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
	

	}


