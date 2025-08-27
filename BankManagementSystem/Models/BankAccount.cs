namespace BankManagementSystem.Models
{
    public abstract class BankAccount
    {
        public int AccountNumber { get; init; }
        public string Name { get; init; } = string.Empty;
        public DateTime DOB { get; init; }
        public string PAN { get; init; } = string.Empty;
        public decimal Balance { get; set; }
        public abstract string AccountType { get; }

        protected BankAccount(int accountNumber, string name, DateTime dob, string pan)
        {
            AccountNumber = accountNumber;
            Name = name.Trim();
            DOB = dob;
            PAN = pan.Trim().ToUpperInvariant();
            Balance = 0m;
        }
    }
}
