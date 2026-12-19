namespace PersonalFinanceManager
{
	internal class Transaction
	{
		public string Type { get; private set; }
		public double Amount { get; private set; }

		public Transaction(string type, double amount)
		{
			Type = type;
			Amount = amount;
		}
	}
}
