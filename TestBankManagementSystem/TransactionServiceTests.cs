using System;
using System.Collections.Generic;
using Xunit;
using Moq;
using BankManagementSystem.Models;
using BankManagementSystem.Services;
using BankManagementSystem.Exceptions;

namespace BankManagementSystem.Tests.Services
{
    public class TransactionServiceTests
    {
        private readonly Mock<IStorageService> _mockStorage;
        private readonly TransactionService _service;

        public TransactionServiceTests()
        {
            _mockStorage = new Mock<IStorageService>();
            _service = new TransactionService(_mockStorage.Object);
        }

        [Fact]
        public void Deposit_ShouldIncreaseBalance_AndSaveTransaction()
        {
            // Arrange
            var acc = new SavingsAccount(101, "Alice", new DateTime(1990, 1, 1), "PAN1") { Balance = 1000 };
            _mockStorage.Setup(s => s.GetAccount(101)).Returns(acc);

            // Act
            _service.Deposit(101, 500);

            // Assert
            Assert.Equal(1500, acc.Balance);
            _mockStorage.Verify(s => s.UpdateAccount(acc), Times.Once);
            _mockStorage.Verify(s => s.SaveTransaction(It.Is<Transaction>(t =>
                t.AccountNumber == 101 && t.TransactionType == "Deposit" && t.Amount == 500)), Times.Once);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-100)]
        public void Deposit_ShouldThrow_WhenAmountNotPositive(decimal amount)
        {
            Assert.Throws<InvalidDepositException>(() => _service.Deposit(101, amount));
        }

        [Fact]
        public void Deposit_ShouldThrow_WhenAccountNotFound()
        {
            _mockStorage.Setup(s => s.GetAccount(999)).Returns((BankAccount)null);
            Assert.Throws<InvalidAccountException>(() => _service.Deposit(999, 100));
        }

        [Fact]
        public void Withdraw_ShouldDecreaseBalance_AndSaveTransaction()
        {
            // Arrange
            var acc = new SavingsAccount(102, "Bob", new DateTime(1985, 5, 5), "PAN2") { Balance = 2000 };
            _mockStorage.Setup(s => s.GetAccount(102)).Returns(acc);

            // Act
            _service.Withdraw(102, 500);

            // Assert
            Assert.Equal(1500, acc.Balance);
            _mockStorage.Verify(s => s.UpdateAccount(acc), Times.Once);
            _mockStorage.Verify(s => s.SaveTransaction(It.Is<Transaction>(t =>
                t.AccountNumber == 102 && t.TransactionType == "Withdraw" && t.Amount == 500)), Times.Once);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-200)]
        public void Withdraw_ShouldThrow_WhenAmountNotPositive(decimal amount)
        {
            var acc = new SavingsAccount(103, "Carl", new DateTime(1980, 3, 3), "PAN3") { Balance = 1000 };
            _mockStorage.Setup(s => s.GetAccount(103)).Returns(acc);

            Assert.Throws<InvalidDepositException>(() => _service.Withdraw(103, amount));
        }

        [Fact]
        public void Withdraw_ShouldThrow_WhenInsufficientBalance()
        {
            var acc = new SavingsAccount(104, "Dana", new DateTime(1992, 2, 2), "PAN4") { Balance = SavingsAccount.MinimumBalance + 100 };
            _mockStorage.Setup(s => s.GetAccount(104)).Returns(acc);

            Assert.Throws<InsufficientBalanceException>(() => _service.Withdraw(104, 200));
        }

        [Fact]
        public void Transfer_ShouldMoveFundsBetweenAccounts()
        {
            // Arrange
            var from = new CurrentAccount(201, "Eve", new DateTime(1991, 1, 1), "PAN5") { Balance = 5000 };
            var to = new SavingsAccount(202, "Frank", new DateTime(1993, 3, 3), "PAN6") { Balance = 1000 };

            _mockStorage.Setup(s => s.GetAccount(201)).Returns(from);
            _mockStorage.Setup(s => s.GetAccount(202)).Returns(to);

            // Act
            _service.Transfer(201, 202, 2000);

            // Assert
            Assert.Equal(3000, from.Balance);
            Assert.Equal(3000, to.Balance);

            _mockStorage.Verify(s => s.UpdateAccount(from), Times.Once);
            _mockStorage.Verify(s => s.UpdateAccount(to), Times.Once);

            _mockStorage.Verify(s => s.SaveTransaction(It.Is<Transaction>(t =>
                t.AccountNumber == 201 && t.TransactionType == "Transfer (Debit)" && t.Amount == 2000)), Times.Once);

            _mockStorage.Verify(s => s.SaveTransaction(It.Is<Transaction>(t =>
                t.AccountNumber == 202 && t.TransactionType == "Transfer (Credit)" && t.Amount == 2000)), Times.Once);
        }

        [Fact]
        public void Transfer_ShouldThrow_WhenSourceAccountNotFound()
        {
            _mockStorage.Setup(s => s.GetAccount(301)).Returns((BankAccount)null);
            Assert.Throws<InvalidAccountException>(() => _service.Transfer(301, 302, 100));
        }

        [Fact]
        public void Transfer_ShouldThrow_WhenDestinationAccountNotFound()
        {
            var from = new SavingsAccount(401, "Greg", new DateTime(1987, 7, 7), "PAN7") { Balance = 1000 };
            _mockStorage.Setup(s => s.GetAccount(401)).Returns(from);
            _mockStorage.Setup(s => s.GetAccount(402)).Returns((BankAccount)null);

            Assert.Throws<InvalidAccountException>(() => _service.Transfer(401, 402, 100));
        }

        [Fact]
        public void Transfer_ShouldThrow_WhenInsufficientBalance()
        {
            var from = new SavingsAccount(501, "Helen", new DateTime(1990, 9, 9), "PAN8") { Balance = SavingsAccount.MinimumBalance + 50 };
            var to = new SavingsAccount(502, "Ian", new DateTime(1988, 8, 8), "PAN9") { Balance = 200 };

            _mockStorage.Setup(s => s.GetAccount(501)).Returns(from);
            _mockStorage.Setup(s => s.GetAccount(502)).Returns(to);

            Assert.Throws<InsufficientBalanceException>(() => _service.Transfer(501, 502, 100));
        }

        [Fact]
        public void GetTransactions_ShouldReturnFromStorage()
        {
            // Arrange
            var txns = new List<Transaction>
            {
                new Transaction { AccountNumber = 601, TransactionType = "Deposit", Amount = 100, Date = DateTime.Now }
            };
            _mockStorage.Setup(s => s.GetTransactions(601)).Returns(txns);

            // Act
            var result = _service.GetTransactions(601);

            // Assert
            Assert.Single(result);
            Assert.Equal("Deposit", result[0].TransactionType);
        }
    }
}
