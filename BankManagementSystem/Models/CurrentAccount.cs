namespace BankManagementSystem.Models
{
    public class CurrentAccount : BankAccount
    {
        public const decimal MinimumBalance = 0m;
        public override string AccountType => "Current";
        public CurrentAccount(int accountNumber, string name, DateTime dob, string pan)
            : base(accountNumber, name, dob, pan) { }
    }
}
