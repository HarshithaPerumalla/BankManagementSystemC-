using BankManagementSystem.Exceptions;
using BankManagementSystem.Services;
using BankManagementSystem.Utils;
using System.Globalization;

namespace BankManagementSystem;

public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("==== Bank Management System ====");

        // Always use CombinedStorageService (File + DB)
        IStorageService storage = new CombinedStorageService(
            new FileStorageService(),
            InitDbAndGetStorage()
        );

        var accountService = new AccountService(storage);
        var transactionService = new TransactionService(storage);

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("==== Main Menu ====");
            Console.WriteLine("1. Account Management");
            Console.WriteLine("2. User Login / New User");
            Console.WriteLine("3. Exit");
            Console.Write("Select: ");
            var option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    AccountManagementMenu(storage);
                    break;

                case "2":
                    UserMenu(accountService, transactionService, storage);
                    break;

                case "3":
                    return;

                default:
                    Console.WriteLine("Invalid option");
                    break;
            }
        }
    }

    private static void AccountManagementMenu(IStorageService storage)
    {
        while (true)
        {
            Console.WriteLine("\n-- Account Management --");
            Console.WriteLine("a) List all accounts");
            Console.WriteLine("b) Reporting");
            Console.WriteLine("x) Back to Main Menu");
            Console.Write("Choice: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "a":
                    foreach (var a in storage.GetAllAccounts())
                        Console.WriteLine($"#{a.AccountNumber} {a.Name} {a.AccountType} -> {a.Balance:0.00}");
                    break;
                case "b":
                    var accts = storage.GetAllAccounts().ToList();
                    Console.WriteLine($"Total Accounts: {accts.Count}");
                    Console.WriteLine($"Total Balance: {accts.Sum(a => a.Balance):0.00}");
                    foreach (var g in accts.GroupBy(a => a.AccountType))
                        Console.WriteLine($"{g.Key}: {g.Count()} accounts, Total {g.Sum(a => a.Balance):0.00}");
                    Console.WriteLine("Top 5 by Balance:");
                    foreach (var a in accts.OrderByDescending(a => a.Balance).Take(5))
                        Console.WriteLine($"#{a.AccountNumber} {a.Name} {a.AccountType} -> {a.Balance:0.00}");
                    break;
                case "x":
                    return;
                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }
        }
    }

    private static void UserMenu(AccountService accountService, TransactionService transactionService, IStorageService storage)
    {
        Console.WriteLine("\n-- Welcome to Bank --");
        Console.WriteLine("1. Existing User");
        Console.WriteLine("2. New User");
        Console.Write("Choice: ");
        var choice = Console.ReadLine();

        int accountNumber;
        if (choice == "1")
        {
            Console.Write("Enter your Account Number: ");
            if (!int.TryParse(Console.ReadLine(), out accountNumber) || storage.GetAccount(accountNumber) == null)
            {
                Console.WriteLine("❌ Invalid Account Number.");
                return;
            }
        }
        else if (choice == "2")
        {
            accountNumber = CreateAccount(accountService);

            if (accountNumber == -1)
            {
                // Underage or failed account creation → return to Main Menu
                return;
            }

            Console.WriteLine("✅ Account created successfully. Redirecting to your main menu...");
        }

        else
        {
            Console.WriteLine("Invalid option.");
            return;
        }

        // User main menu loop
        while (true)
        {
            Console.WriteLine("\n-- User Menu --");
            Console.WriteLine("1. Deposit");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. Transfer");
            Console.WriteLine("4. View Transactions");
            Console.WriteLine("5. View Account Details");
            Console.WriteLine("6. Exit to Main Menu");
            Console.Write("Select: ");
            var opt = Console.ReadLine();

            try
            {
                switch (opt)
                {
                    case "1":
                        Console.Write("Amount: "); decimal amtD = decimal.Parse(Console.ReadLine()!);
                        transactionService.Deposit(accountNumber, amtD);
                        Console.WriteLine("✅ Deposit successful.");
                        break;

                    case "2":
                        Console.Write("Amount: "); decimal amtW = decimal.Parse(Console.ReadLine()!);
                        transactionService.Withdraw(accountNumber, amtW);
                        Console.WriteLine("✅ Withdrawal successful.");
                        break;

                    case "3":
                        Console.Write("To Account: "); int to = int.Parse(Console.ReadLine()!);
                        Console.Write("Amount: "); decimal amtT = decimal.Parse(Console.ReadLine()!);
                        transactionService.Transfer(accountNumber, to, amtT);
                        Console.WriteLine("✅ Transfer successful.");
                        break;

                    case "4":
                        var txs = transactionService.GetTransactions(accountNumber);
                        Console.WriteLine("DateTime | AccType | TxType | Amount");
                        foreach (var t in txs)
                            Console.WriteLine($"{t.Date:yyyy-MM-dd HH:mm:ss} | {t.AccountType} | {t.TransactionType} | {t.Amount}");
                        break;

                    case "5": // <-- new case for account details
                        var acc = storage.GetAccount(accountNumber);
                        Console.WriteLine("\n--- Account Details ---");
                        Console.WriteLine($"Account Number: {acc.AccountNumber}");
                        Console.WriteLine($"Name: {acc.Name}");
                        Console.WriteLine($"DOB: {acc.DOB:yyyy-MM-dd}");
                        Console.WriteLine($"PAN: {acc.PAN}");
                        Console.WriteLine($"Type: {acc.AccountType}");
                        Console.WriteLine($"Balance: {acc.Balance:0.00}");
                        break;

                    case "6":
                        return;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
            }
        }
    }

    private static int CreateAccount(AccountService accountService)
    {
        Console.Write("Name: ");
        var name = Console.ReadLine() ?? string.Empty;

        DateTime dob;
        while (true)
        {
            Console.Write("DOB (yyyy-MM-dd): ");
            var dobStr = Console.ReadLine();

            try
            {
                if (!DateTime.TryParseExact(
                        dobStr,
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out dob))
                {
                    throw new ArgumentException("Invalid DOB format. Expected yyyy-MM-dd.");
                }

                // ✅ Age check
                if (AgeCalculator.CalculateAge(dob) < 18)
                {
                    Console.WriteLine("❌ Applicant must be 18 or older. Redirecting to main menu...");
                    return -1;
                }

                break;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"❌ {ex.Message}");
            }
        }

        string pan;
        while (true)
        {
            Console.Write("PAN (e.g., ABCDE1234F): ");
            pan = (Console.ReadLine() ?? string.Empty).Trim().ToUpperInvariant();

            if (!System.Text.RegularExpressions.Regex.IsMatch(pan, @"^[A-Z]{5}[0-9]{4}[A-Z]$"))
            {
                Console.WriteLine("❌ Invalid PAN format");
                continue;
            }
            break; // valid PAN → continue
        }

        Console.Write("Account Type (Savings/Current): ");
        var type = Console.ReadLine() ?? "Savings";

        try
        {
            var acc = accountService.CreateAccount(name, dob, pan, type);
            Console.WriteLine($"✅ Account created. Number: {acc.AccountNumber} | Type: {acc.AccountType}");
            return acc.AccountNumber;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ {ex.Message}");
            return -1;
        }
    }


    private static IStorageService InitDbAndGetStorage()
    {
        DbHelper.EnsureSchema();
        return new DatabaseStorageService();
    }
}

