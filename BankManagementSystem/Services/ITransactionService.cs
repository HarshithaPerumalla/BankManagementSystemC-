using BankManagementSystem.Models;

namespace BankManagementSystem.Services
{
    public interface ITransactionService
    {
        void Deposit(int accountNumber, decimal amount);
        void Withdraw(int accountNumber, decimal amount);
        void Transfer(int fromAccount, int toAccount, decimal amount);
        List<Transaction> GetTransactions(int accountNumber);
    }
}
