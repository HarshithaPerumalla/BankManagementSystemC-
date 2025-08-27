using BankManagementSystem.Models;

namespace BankManagementSystem.Services
{
    public class CombinedStorageService : IStorageService
    {
        private readonly IStorageService _primary;   // file
        private readonly IStorageService _secondary; // db
        public CombinedStorageService(IStorageService primary, IStorageService secondary)
        { _primary = primary; _secondary = secondary; }

        public bool AccountExistsByPAN(string pan) =>
            _primary.AccountExistsByPAN(pan) || _secondary.AccountExistsByPAN(pan);

        public IEnumerable<BankAccount> GetAllAccounts()
        {
            var dict = new Dictionary<int, BankAccount>();
            foreach (var a in _primary.GetAllAccounts()) dict[a.AccountNumber] = a;
            foreach (var a in _secondary.GetAllAccounts()) dict[a.AccountNumber] = a;
            return dict.Values;
        }

        public BankAccount? GetAccount(int accountNumber) =>
            _primary.GetAccount(accountNumber) ?? _secondary.GetAccount(accountNumber);

        public void SaveAccount(BankAccount account)
        { _primary.SaveAccount(account); _secondary.SaveAccount(account); }

        public void UpdateAccount(BankAccount account)
        { _primary.UpdateAccount(account); _secondary.UpdateAccount(account); }

        public void SaveTransaction(Transaction transaction)
        { _primary.SaveTransaction(transaction); _secondary.SaveTransaction(transaction); }

        public List<Transaction> GetTransactions(int accountNumber)
        {
            var p = _primary.GetTransactions(accountNumber);
            return p.OrderBy(t => t.Date).ToList();
        }
    }
}
