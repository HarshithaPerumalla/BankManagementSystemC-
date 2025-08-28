using System;
using System.Collections.Generic;
using Xunit;
using Moq;
using BankManagementSystem.Services;
using BankManagementSystem.Models;
using BankManagementSystem.Exceptions;

namespace BankManagementSystem.Tests.Services
{
    public class AccountServiceTests
    {
        private readonly Mock<IStorageService> _mockStorage;
        private readonly AccountService _accountService;

        public AccountServiceTests()
        {
            _mockStorage = new Mock<IStorageService>();
            _accountService = new AccountService(_mockStorage.Object);
        }

        [Fact]
        public void CreateAccount_ShouldThrow_WhenUnderAge()
        {
            // Arrange
            DateTime dob = DateTime.Today.AddYears(-17);

            // Act & Assert
            Assert.Throws<UnderAgeException>(() =>
                _accountService.CreateAccount("Test User", dob, "ABCDE1234F", "savings"));
        }

        [Fact]
        public void CreateAccount_ShouldThrow_WhenDuplicatePAN()
        {
            // Arrange
            DateTime dob = DateTime.Today.AddYears(-25);
            _mockStorage.Setup(s => s.AccountExistsByPAN("ABCDE1234F")).Returns(true);

            // Act & Assert
            Assert.Throws<DuplicateAccountException>(() =>
                _accountService.CreateAccount("Test User", dob, "ABCDE1234F", "savings"));
        }

        [Theory]
        [InlineData("savings", typeof(SavingsAccount))]
        [InlineData("current", typeof(CurrentAccount))]
        [InlineData("SAVINGS", typeof(SavingsAccount))] // case-insensitive check
        public void CreateAccount_ShouldCreateCorrectAccountType(string accountType, Type expectedType)
        {
            // Arrange
            DateTime dob = DateTime.Today.AddYears(-30);
            string pan = Guid.NewGuid().ToString();
            _mockStorage.Setup(s => s.AccountExistsByPAN(It.IsAny<string>())).Returns(false);
            _mockStorage.Setup(s => s.GetAllAccounts()).Returns(new List<BankAccount>());
            _mockStorage.Setup(s => s.SaveAccount(It.IsAny<BankAccount>()));

            // Act
            BankAccount account = _accountService.CreateAccount("User", dob, pan, accountType);

            // Assert
            Assert.IsType(expectedType, account);
            _mockStorage.Verify(s => s.SaveAccount(It.IsAny<BankAccount>()), Times.Once);
        }

        [Fact]
        public void GetAccount_ShouldReturn_WhenExists()
        {
            // Arrange
            var acc = new SavingsAccount(1001, "User", DateTime.Today.AddYears(-22), "ABCDE1234F");
            _mockStorage.Setup(s => s.GetAccount(1001)).Returns(acc);

            // Act
            var result = _accountService.GetAccount(1001);

            // Assert
            Assert.Equal(acc, result);
        }

        [Fact]
        public void GetAccount_ShouldThrow_WhenNotFound()
        {
            // Arrange
            _mockStorage.Setup(s => s.GetAccount(9999)).Returns((BankAccount)null);

            // Act & Assert
            Assert.Throws<InvalidAccountException>(() => _accountService.GetAccount(9999));
        }

        [Fact]
        public void GetAllAccounts_ShouldReturnAccounts()
        {
            // Arrange
            var accounts = new List<BankAccount>
            {
                new SavingsAccount(1001, "User1", DateTime.Today.AddYears(-30), "PAN1"),
                new CurrentAccount(1002, "User2", DateTime.Today.AddYears(-40), "PAN2")
            };
            _mockStorage.Setup(s => s.GetAllAccounts()).Returns(accounts);

            // Act
            var result = _accountService.GetAllAccounts();

            // Assert
            Assert.Equal(2, System.Linq.Enumerable.Count(result));
        }
    }
}
