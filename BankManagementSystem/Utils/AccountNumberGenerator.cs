using BankManagementSystem.Services;

namespace BankManagementSystem.Utils
{
    public static class AccountNumberGenerator
    {
        private static readonly Random _rng = new();

        public static int GenerateUnique(IStorageService storage)
        {
            int candidate; int attempts = 0;
            do
            {
                candidate = _rng.Next(10000000, 99999999); // 8-digit
                attempts++;
                if (attempts > 1_000_000) throw new Exception("Failed to generate unique account number.");
            } while (storage.GetAccount(candidate) != null);

            return candidate;
        }
    }
}
