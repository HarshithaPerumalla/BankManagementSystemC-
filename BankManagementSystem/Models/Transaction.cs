namespace BankManagementSystem.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public int AccountNumber { get; set; }
        public decimal Amount { get; set; }
        public string TransactionType { get; set; } = string.Empty; // Deposit/Withdraw/Transfer (Debit|Credit)
        public string AccountType { get; set; } = string.Empty;     // Savings/Current
        public DateTime Date { get; set; }
    }
}
