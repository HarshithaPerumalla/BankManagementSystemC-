using BankManagementSystem.Models;

namespace BankManagementSystem.Services
{
    public interface IStorageService
    {
        // Accounts
        void SaveAccount(BankAccount account);   // insert/upsert
        void UpdateAccount(BankAccount account); // update
        BankAccount? GetAccount(int accountNumber);
        IEnumerable<BankAccount> GetAllAccounts();
        bool AccountExistsByPAN(string pan);

        // Transactions
        void SaveTransaction(Transaction transaction);
        List<Transaction> GetTransactions(int accountNumber);
    }
}
