using BankManagementSystem.Models;
using BankManagementSystem.Utils;
using System.Text.Json;

namespace BankManagementSystem.Services
{
    public class FileStorageService : IStorageService
    {
        private readonly string _accountsPath;
        private readonly string _transactionsPath;

        private List<BankAccount> _accounts = new();
        private List<Transaction> _transactions = new();

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true,
            Converters = { new BankAccountConverter() }
        };

        public FileStorageService(string? accountsPath = null, string? transactionsPath = null)
        {
            var projectRoot = Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;
            _accountsPath = accountsPath ?? Path.Combine(projectRoot, "Data", "accounts.json");
            _transactionsPath = transactionsPath ?? Path.Combine(projectRoot, "Data", "transactions.json");

            Directory.CreateDirectory(Path.GetDirectoryName(_accountsPath)!);
            Directory.CreateDirectory(Path.GetDirectoryName(_transactionsPath)!);

            LoadData();
        }

        private void LoadData()
        {
            if (File.Exists(_accountsPath))
                _accounts = JsonSerializer.Deserialize<List<BankAccount>>(File.ReadAllText(_accountsPath), _jsonOptions)
                            ?? new List<BankAccount>();

            if (File.Exists(_transactionsPath))
                _transactions = JsonSerializer.Deserialize<List<Transaction>>(File.ReadAllText(_transactionsPath), _jsonOptions)
                                ?? new List<Transaction>();
        }

        private void SaveAccounts() =>
            File.WriteAllText(_accountsPath, JsonSerializer.Serialize(_accounts, _jsonOptions));

        private void SaveTransactions() =>
            File.WriteAllText(_transactionsPath, JsonSerializer.Serialize(_transactions, _jsonOptions));

        public bool AccountExistsByPAN(string pan) =>
            _accounts.Any(a => a.PAN.Equals(pan, StringComparison.OrdinalIgnoreCase));

        public IEnumerable<BankAccount> GetAllAccounts() => _accounts;

        public BankAccount? GetAccount(int accountNumber) =>
            _accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);

        public void SaveAccount(BankAccount account)
        {
            var index = _accounts.FindIndex(a => a.AccountNumber == account.AccountNumber);
            if (index >= 0)
                _accounts[index] = account;
            else
                _accounts.Add(account);

            SaveAccounts();
        }

        public void UpdateAccount(BankAccount account) => SaveAccount(account);

        public void DeleteAccount(int accountNumber)
        {
            _accounts.RemoveAll(a => a.AccountNumber == accountNumber);
            _transactions.RemoveAll(t => t.AccountNumber == accountNumber);
            SaveAccounts();
            SaveTransactions();
        }

        public void SaveTransaction(Transaction transaction)
        {
            _transactions.Add(transaction);
            SaveTransactions();
        }

        public List<Transaction> GetTransactions(int accountNumber) =>
            _transactions.Where(t => t.AccountNumber == accountNumber).OrderBy(t => t.Date).ToList();
    }
}

