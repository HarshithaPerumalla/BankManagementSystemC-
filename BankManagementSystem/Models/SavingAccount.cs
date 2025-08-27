namespace BankManagementSystem.Models
{
    public class SavingsAccount : BankAccount
    {
        public const decimal MinimumBalance = 500m;
        public override string AccountType => "Savings";
        public SavingsAccount(int accountNumber, string name, DateTime dob, string pan)
            : base(accountNumber, name, dob, pan) { }
    }
}
