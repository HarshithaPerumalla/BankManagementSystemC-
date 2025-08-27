using BankManagementSystem.Models;

namespace BankManagementSystem.Services
{
    public interface IAccountService
    {
        BankAccount CreateAccount(string name, DateTime dob, string pan, string accountType);
        BankAccount GetAccount(int accountNumber);
        IEnumerable<BankAccount> GetAllAccounts();
    }
}
