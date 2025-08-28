using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using BankManagementSystem.Models;
using BankManagementSystem.Services;
using BankManagementSystem.Utils;

namespace BankManagementSystem.Tests.Services
{
    public class DatabaseStorageServiceTests
    {
        private readonly DatabaseStorageService _service;

        public DatabaseStorageServiceTests()
        {
            // ⚠️ Ensure DbHelper.ConnectionString points to a TEST database
            _service = new DatabaseStorageService();

            // Optional: clear test tables before each test
            TestDbHelper.ResetTestDatabase();
        }

        [Fact]
        public void SaveAccount_And_GetAccount_ShouldPersistData()
        {
            // Arrange
            var acc = new SavingsAccount(2001, "Test User", new DateTime(1995, 5, 20), "PAN9999")
            {
                Balance = 5000
            };

            // Act
            _service.SaveAccount(acc);
            var result = _service.GetAccount(2001);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(acc.AccountNumber, result!.AccountNumber);
            Assert.Equal(acc.Name, result.Name);
            Assert.Equal(acc.PAN, result.PAN);
            Assert.Equal(acc.Balance, result.Balance);
        }

        [Fact]
        public void AccountExistsByPAN_ShouldReturnTrue_WhenAccountExists()
        {
            // Arrange
            var acc = new CurrentAccount(2002, "PAN User", new DateTime(1990, 1, 1), "PAN1234");
            _service.SaveAccount(acc);

            // Act
            var exists = _service.AccountExistsByPAN("PAN1234");

            // Assert
            Assert.True(exists);
        }

        [Fact]
        public void GetAllAccounts_ShouldReturnInsertedAccounts()
        {
            // Arrange
            _service.SaveAccount(new SavingsAccount(2003, "UserA", new DateTime(1992, 2, 2), "PAN-A") { Balance = 1000 });
            _service.SaveAccount(new CurrentAccount(2004, "UserB", new DateTime(1985, 3, 3), "PAN-B") { Balance = 2000 });

            // Act
            var accounts = _service.GetAllAccounts().ToList();

            // Assert
            Assert.True(accounts.Count >= 2);
            Assert.Contains(accounts, a => a.AccountNumber == 2003);
            Assert.Contains(accounts, a => a.AccountNumber == 2004);
        }

        [Fact]
        public void SaveTransaction_And_GetTransactions_ShouldWork()
        {
            // Arrange
            var acc = new SavingsAccount(2005, "TxnUser", new DateTime(1991, 4, 4), "PAN-TXN");
            _service.SaveAccount(acc);

            var txn1 = new Transaction
            {
                AccountNumber = 2005,
                AccountType = acc.AccountType,
                TransactionType = "Deposit",
                Amount = 1000,
                Date = new DateTime(2023, 1, 1)
            };
            var txn2 = new Transaction
            {
                AccountNumber = 2005,
                AccountType = acc.AccountType,
                TransactionType = "Withdraw",
                Amount = 500,
                Date = new DateTime(2023, 1, 2)
            };

            // Act
            _service.SaveTransaction(txn1);
            _service.SaveTransaction(txn2);
            var txns = _service.GetTransactions(2005);

            // Assert
            Assert.Equal(2, txns.Count);
            Assert.Equal("Deposit", txns[0].TransactionType);
            Assert.Equal("Withdraw", txns[1].TransactionType);
        }
    }

    /// <summary>
    /// Utility for cleaning test DB before each test.
    /// You should implement this with raw SQL TRUNCATE/DELETE on Accounts + Transactions.
    /// </summary>
    public static class TestDbHelper
    {
        public static void ResetTestDatabase()
        {
            using var conn = new Microsoft.Data.SqlClient.SqlConnection(DbHelper.ConnectionString);
            conn.Open();

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Transactions; DELETE FROM Accounts;";
                cmd.ExecuteNonQuery();
            }
        }
    }
}
