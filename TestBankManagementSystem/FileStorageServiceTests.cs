using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Xunit;
using BankManagementSystem.Models;
using BankManagementSystem.Services;

namespace BankManagementSystem.Tests.Services
{
    public class FileStorageServiceTests : IDisposable
    {
        private readonly string _testDir;
        private readonly string _accountsFile;
        private readonly string _transactionsFile;
        private readonly FileStorageService _service;

        public FileStorageServiceTests()
        {
            // Create temp directory for each test run
            _testDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(_testDir);

            _accountsFile = Path.Combine(_testDir, "accounts.csv");
            _transactionsFile = Path.Combine(_testDir, "transactions.csv");

            _service = new FileStorageService(_accountsFile, _transactionsFile);
        }

        public void Dispose()
        {
            if (Directory.Exists(_testDir))
                Directory.Delete(_testDir, recursive: true);
        }

        [Fact]
        public void SaveAccount_And_GetAccount_ShouldWork()
        {
            // Arrange
            var acc = new SavingsAccount(1001, "Alice", new DateTime(1990, 1, 1), "PAN123")
            {
                Balance = 1000
            };

            // Act
            _service.SaveAccount(acc);
            var loaded = _service.GetAccount(1001);

            // Assert
            Assert.NotNull(loaded);
            Assert.Equal("Alice", loaded!.Name);
            Assert.Equal(1000, loaded.Balance);
        }

        [Fact]
        public void UpdateAccount_ShouldOverwriteExistingAccount()
        {
            // Arrange
            var acc = new SavingsAccount(1002, "Bob", new DateTime(1992, 2, 2), "PAN456")
            {
                Balance = 500
            };
            _service.SaveAccount(acc);

            acc.Balance = 2000;

            // Act
            _service.UpdateAccount(acc);
            var loaded = _service.GetAccount(1002);

            // Assert
            Assert.NotNull(loaded);
            Assert.Equal(2000, loaded!.Balance);
        }

        [Theory]
        [InlineData("PAN123", true)]
        [InlineData("PAN999", false)]
        public void AccountExistsByPAN_ShouldReturnCorrectResult(string pan, bool expected)
        {
            // Arrange
            var acc = new CurrentAccount(1003, "Charlie", new DateTime(1985, 3, 3), "PAN123");
            _service.SaveAccount(acc);

            // Act
            var result = _service.AccountExistsByPAN(pan);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void GetAllAccounts_ShouldReturnAllSavedAccounts()
        {
            // Arrange
            _service.SaveAccount(new SavingsAccount(1004, "Diana", new DateTime(1993, 4, 4), "PAN111") { Balance = 500 });
            _service.SaveAccount(new CurrentAccount(1005, "Evan", new DateTime(1980, 5, 5), "PAN222") { Balance = 1500 });

            // Act
            var accounts = _service.GetAllAccounts().ToList();

            // Assert
            Assert.Equal(2, accounts.Count);
            Assert.Contains(accounts, a => a.Name == "Diana");
            Assert.Contains(accounts, a => a.Name == "Evan");
        }

        [Fact]
        public void SaveTransaction_And_GetTransactions_ShouldWork()
        {
            // Arrange
            var txn1 = new Transaction
            {
                Date = new DateTime(2023, 1, 1, 10, 0, 0),
                AccountNumber = 1006,
                AccountType = "Savings",
                TransactionType = "Deposit",
                Amount = 1000
            };
            var txn2 = new Transaction
            {
                Date = new DateTime(2023, 1, 2, 12, 0, 0),
                AccountNumber = 1006,
                AccountType = "Savings",
                TransactionType = "Withdraw",
                Amount = 500
            };

            // Act
            _service.SaveTransaction(txn1);
            _service.SaveTransaction(txn2);
            var txns = _service.GetTransactions(1006);

            // Assert
            Assert.Equal(2, txns.Count);
            Assert.Equal("Deposit", txns[0].TransactionType);
            Assert.Equal("Withdraw", txns[1].TransactionType);
        }

        [Fact]
        public void GetTransactions_ShouldReturnEmpty_WhenNoFileExists()
        {
            // Arrange
            File.Delete(_transactionsFile);

            // Act
            var txns = _service.GetTransactions(9999);

            // Assert
            Assert.Empty(txns);
        }
    }
}
