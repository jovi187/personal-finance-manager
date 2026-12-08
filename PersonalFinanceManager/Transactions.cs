using System;

public class Transaction
{

	public string Type { get; set; }
	public double Amount { get; set; }
	public Transaction( string type, double amount)
	{Type = type;
		Amount = amount;
	}
}
