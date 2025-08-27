using BankManagementSystem.Exceptions;
using BankManagementSystem.Models;

namespace BankManagementSystem.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly IStorageService _storage;
        public TransactionService(IStorageService storage) => _storage = storage;

        public void Deposit(int accountNumber, decimal amount)
        {
            if (amount <= 0) throw new InvalidDepositException("Deposit amount must be positive.");
            var acc = _storage.GetAccount(accountNumber) ?? throw new InvalidAccountException("Account not found.");

            acc.Balance += amount;
            _storage.UpdateAccount(acc);
            _storage.SaveTransaction(new Transaction
            {
                AccountNumber = acc.AccountNumber,
                TransactionType = "Deposit",
                Amount = amount,
                Date = DateTime.Now,
                AccountType = acc.AccountType
            });
        }

        public void Withdraw(int accountNumber, decimal amount)
        {
            if (amount <= 0) throw new InvalidDepositException("Withdrawal amount must be positive.");
            var acc = _storage.GetAccount(accountNumber) ?? throw new InvalidAccountException("Account not found.");

            decimal min = acc is SavingsAccount ? SavingsAccount.MinimumBalance : CurrentAccount.MinimumBalance;
            if (acc.Balance - amount < min)
                throw new InsufficientBalanceException($"Insufficient funds. Must maintain minimum balance {min:0.00}.");

            acc.Balance -= amount;
            _storage.UpdateAccount(acc);
            _storage.SaveTransaction(new Transaction
            {
                AccountNumber = acc.AccountNumber,
                TransactionType = "Withdraw",
                Amount = amount,
                Date = DateTime.Now,
                AccountType = acc.AccountType
            });
        }

        public void Transfer(int fromAccount, int toAccount, decimal amount)
        {
            if (amount <= 0) throw new InvalidDepositException("Transfer amount must be positive.");

            var from = _storage.GetAccount(fromAccount) ?? throw new InvalidAccountException("Source account not found.");
            var to = _storage.GetAccount(toAccount) ?? throw new InvalidAccountException("Destination account not found.");

            decimal min = from is SavingsAccount ? SavingsAccount.MinimumBalance : CurrentAccount.MinimumBalance;
            if (from.Balance - amount < min)
                throw new InsufficientBalanceException($"Insufficient funds. Must maintain minimum balance {min:0.00}.");

            from.Balance -= amount;
            to.Balance += amount;
            _storage.UpdateAccount(from);
            _storage.UpdateAccount(to);

            _storage.SaveTransaction(new Transaction
            {
                AccountNumber = from.AccountNumber,
                TransactionType = "Transfer (Debit)",
                Amount = amount,
                Date = DateTime.Now,
                AccountType = from.AccountType
            });
            _storage.SaveTransaction(new Transaction
            {
                AccountNumber = to.AccountNumber,
                TransactionType = "Transfer (Credit)",
                Amount = amount,
                Date = DateTime.Now,
                AccountType = to.AccountType
            });
        }

        public List<Transaction> GetTransactions(int accountNumber) =>
            _storage.GetTransactions(accountNumber);
    }
}
