using BankManagementSystem.Utils;
using System;
using Xunit;

namespace BankManagementSystem.Tests
{
    public class AgeCalculatorTests
    {
        [Fact]
        public void CalculateAge_ShouldReturnCorrectAge_WhenBirthdayAlreadyPassed()
        {
            var dob = DateTime.Today.AddYears(-30).AddDays(-1); // turned 30 yesterday
            var result = AgeCalculator.CalculateAge(dob);
            Assert.Equal(30, result);
        }

        [Fact]
        public void CalculateAge_ShouldReturnCorrectAge_WhenBirthdayIsToday()
        {
            var dob = DateTime.Today.AddYears(-25); // birthday today
            var result = AgeCalculator.CalculateAge(dob);
            Assert.Equal(25, result);
        }

        [Fact]
        public void CalculateAge_ShouldReturnCorrectAge_WhenBirthdayNotYetReachedThisYear()
        {
            var dob = DateTime.Today.AddYears(-40).AddDays(1); // will turn 40 tomorrow
            var result = AgeCalculator.CalculateAge(dob);
            Assert.Equal(39, result);
        }

        [Fact]
        public void CalculateAge_ShouldReturnZero_WhenDobIsToday()
        {
            var dob = DateTime.Today;
            var result = AgeCalculator.CalculateAge(dob);
            Assert.Equal(0, result);
        }

        [Fact]
        public void CalculateAge_ShouldHandleLeapYearBirthdays()
        {
            var dob = new DateTime(2000, 2, 29); // Leap day
            var today = new DateTime(DateTime.Today.Year, 3, 1); // first day after Feb
            int expectedAge = today.Year - dob.Year;
            if (dob.Date > today.AddYears(-expectedAge)) expectedAge--;

            var result = AgeCalculator.CalculateAge(dob);

            Assert.Equal(expectedAge, result);
        }
    }
}
