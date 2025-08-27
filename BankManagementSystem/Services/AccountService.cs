using BankManagementSystem.Exceptions;
using BankManagementSystem.Models;
using BankManagementSystem.Utils;

namespace BankManagementSystem.Services
{
    public class AccountService : IAccountService
    {
        private readonly IStorageService _storage;
        public AccountService(IStorageService storage) => _storage = storage;

        public BankAccount CreateAccount(string name, DateTime dob, string pan, string accountType)
        {
            if (AgeCalculator.CalculateAge(dob) < 18)
                throw new UnderAgeException("Applicant must be 18 or older.");

            if (_storage.AccountExistsByPAN(pan))
                throw new DuplicateAccountException($"An account already exists for PAN: {pan}.");

            int accNo = AccountNumberGenerator.GenerateUnique(_storage);

            BankAccount acc = accountType.Trim().Equals("current", StringComparison.OrdinalIgnoreCase)
                ? new CurrentAccount(accNo, name, dob, pan)
                : new SavingsAccount(accNo, name, dob, pan);

            _storage.SaveAccount(acc);
            return acc;
        }

        public BankAccount GetAccount(int accountNumber) =>
            _storage.GetAccount(accountNumber) ?? throw new InvalidAccountException("Account not found.");

        public IEnumerable<BankAccount> GetAllAccounts() => _storage.GetAllAccounts();
    }
}
