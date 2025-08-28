using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using Moq;
using BankManagementSystem.Models;
using BankManagementSystem.Services;

namespace BankManagementSystem.Tests.Services
{
    public class CombinedStorageServiceTests
    {
        private readonly Mock<IStorageService> _primary;
        private readonly Mock<IStorageService> _secondary;
        private readonly CombinedStorageService _service;

        public CombinedStorageServiceTests()
        {
            _primary = new Mock<IStorageService>();
            _secondary = new Mock<IStorageService>();
            _service = new CombinedStorageService(_primary.Object, _secondary.Object);
        }

        [Theory]
        [InlineData(true, false, true)]
        [InlineData(false, true, true)]
        [InlineData(true, true, true)]
        [InlineData(false, false, false)]
        public void AccountExistsByPAN_ShouldCheckBothStorages(bool primaryHas, bool secondaryHas, bool expected)
        {
            // Arrange
            _primary.Setup(s => s.AccountExistsByPAN("PAN123")).Returns(primaryHas);
            _secondary.Setup(s => s.AccountExistsByPAN("PAN123")).Returns(secondaryHas);

            // Act
            var result = _service.AccountExistsByPAN("PAN123");

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void GetAllAccounts_ShouldMergeWithoutDuplicates()
        {
            // Arrange
            var acc1 = new SavingsAccount(1001, "User1", DateTime.Today.AddYears(-25), "PAN1");
            var acc2 = new CurrentAccount(1002, "User2", DateTime.Today.AddYears(-30), "PAN2");
            var accDuplicate = new SavingsAccount(1001, "User1Duplicate", DateTime.Today.AddYears(-25), "PAN1");

            _primary.Setup(s => s.GetAllAccounts()).Returns(new List<BankAccount> { acc1 });
            _secondary.Setup(s => s.GetAllAccounts()).Returns(new List<BankAccount> { acc2, accDuplicate });

            // Act
            var result = _service.GetAllAccounts().ToList();

            // Assert
            Assert.Equal(2, result.Count); // Deduplicated by AccountNumber
            Assert.Contains(result, a => a.AccountNumber == 1001);
            Assert.Contains(result, a => a.AccountNumber == 1002);
        }

        [Fact]
        public void GetAccount_ShouldReturnFromPrimaryIfExists()
        {
            // Arrange
            var acc = new SavingsAccount(1001, "PrimaryUser", DateTime.Today.AddYears(-20), "PAN1");
            _primary.Setup(s => s.GetAccount(1001)).Returns(acc);
            _secondary.Setup(s => s.GetAccount(1001)).Returns((BankAccount)null);

            // Act
            var result = _service.GetAccount(1001);

            // Assert
            Assert.Equal(acc, result);
        }

        [Fact]
        public void GetAccount_ShouldReturnFromSecondaryIfNotInPrimary()
        {
            // Arrange
            var acc = new CurrentAccount(1002, "SecondaryUser", DateTime.Today.AddYears(-22), "PAN2");
            _primary.Setup(s => s.GetAccount(1002)).Returns((BankAccount)null);
            _secondary.Setup(s => s.GetAccount(1002)).Returns(acc);

            // Act
            var result = _service.GetAccount(1002);

            // Assert
            Assert.Equal(acc, result);
        }

        [Fact]
        public void SaveAccount_ShouldCallBothStorages()
        {
            // Arrange
            var acc = new SavingsAccount(1001, "User", DateTime.Today.AddYears(-20), "PAN1");

            // Act
            _service.SaveAccount(acc);

            // Assert
            _primary.Verify(s => s.SaveAccount(acc), Times.Once);
            _secondary.Verify(s => s.SaveAccount(acc), Times.Once);
        }

        [Fact]
        public void UpdateAccount_ShouldCallBothStorages()
        {
            // Arrange
            var acc = new CurrentAccount(1002, "User", DateTime.Today.AddYears(-22), "PAN2");

            // Act
            _service.UpdateAccount(acc);

            // Assert
            _primary.Verify(s => s.UpdateAccount(acc), Times.Once);
            _secondary.Verify(s => s.UpdateAccount(acc), Times.Once);
        }

        [Fact]
        public void SaveTransaction_ShouldCallBothStorages()
        {
            // Arrange
            var transaction = new Transaction { AccountNumber = 1001, Amount = 500, Date = DateTime.Now };

            // Act
            _service.SaveTransaction(transaction);

            // Assert
            _primary.Verify(s => s.SaveTransaction(transaction), Times.Once);
            _secondary.Verify(s => s.SaveTransaction(transaction), Times.Once);
        }

        [Fact]
        public void GetTransactions_ShouldMergeAndSortByDate()
        {
            // Arrange
            var t1 = new Transaction { AccountNumber = 1001, Amount = 100, Date = new DateTime(2023, 1, 1) };
            var t2 = new Transaction { AccountNumber = 1001, Amount = 200, Date = new DateTime(2023, 1, 3) };
            var t3 = new Transaction { AccountNumber = 1001, Amount = 300, Date = new DateTime(2023, 1, 2) };

            _primary.Setup(s => s.GetTransactions(1001)).Returns(new List<Transaction> { t1 });
            _secondary.Setup(s => s.GetTransactions(1001)).Returns(new List<Transaction> { t2, t3 });

            // Act
            var result = _service.GetTransactions(1001);

            // Assert
            Assert.Equal(3, result.Count);
            Assert.True(result.SequenceEqual(result.OrderBy(t => t.Date))); // sorted by Date
        }
    }
}
