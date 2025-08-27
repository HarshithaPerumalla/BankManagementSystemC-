using BankManagementSystem.Models;
using BankManagementSystem.Utils;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BankManagementSystem.Services
{
    public class DatabaseStorageService : IStorageService
    {
        public bool AccountExistsByPAN(string pan)
        {
            using var conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(1) FROM Accounts WHERE PAN=@p";
            cmd.Parameters.Add(new SqlParameter("@p", SqlDbType.NVarChar, 20) { Value = pan.ToUpperInvariant() });
            return (int)cmd.ExecuteScalar()! > 0;
        }

        public IEnumerable<BankAccount> GetAllAccounts()
        {
            using var conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT AccountNumber, Name, DOB, PAN, AccountType, Balance FROM Accounts";
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                int num = rdr.GetInt32(0);
                string name = rdr.GetString(1);
                DateTime dob = rdr.GetDateTime(2);
                string pan = rdr.GetString(3);
                string type = rdr.GetString(4);
                decimal bal = rdr.GetDecimal(5);

                BankAccount acc = type.Equals("Current", StringComparison.OrdinalIgnoreCase)
                    ? new CurrentAccount(num, name, dob, pan)
                    : new SavingsAccount(num, name, dob, pan);
                acc.Balance = bal;
                yield return acc;
            }
        }

        public BankAccount? GetAccount(int accountNumber)
        {
            using var conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT AccountNumber, Name, DOB, PAN, AccountType, Balance FROM Accounts WHERE AccountNumber=@n";
            cmd.Parameters.AddWithValue("@n", accountNumber);
            using var rdr = cmd.ExecuteReader();
            if (!rdr.Read()) return null;

            int num = rdr.GetInt32(0);
            string name = rdr.GetString(1);
            DateTime dob = rdr.GetDateTime(2);
            string pan = rdr.GetString(3);
            string type = rdr.GetString(4);
            decimal bal = rdr.GetDecimal(5);

            BankAccount acc = type.Equals("Current", StringComparison.OrdinalIgnoreCase)
                ? new CurrentAccount(num, name, dob, pan)
                : new SavingsAccount(num, name, dob, pan);
            acc.Balance = bal;
            return acc;
        }

        public void SaveAccount(BankAccount account)
        {
            using var conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
MERGE Accounts AS target
USING (SELECT @n AS AccountNumber) AS s
ON target.AccountNumber = s.AccountNumber
WHEN MATCHED THEN 
  UPDATE SET Name=@name, DOB=@dob, PAN=@pan, AccountType=@type, Balance=@bal
WHEN NOT MATCHED THEN 
  INSERT (AccountNumber, Name, DOB, PAN, AccountType, Balance)
  VALUES (@n, @name, @dob, @pan, @type, @bal);";
            cmd.Parameters.AddWithValue("@n", account.AccountNumber);
            cmd.Parameters.AddWithValue("@name", account.Name);
            cmd.Parameters.AddWithValue("@dob", account.DOB);
            cmd.Parameters.AddWithValue("@pan", account.PAN);
            cmd.Parameters.AddWithValue("@type", account.AccountType);
            cmd.Parameters.AddWithValue("@bal", account.Balance);
            cmd.ExecuteNonQuery();
        }

        public void UpdateAccount(BankAccount account) => SaveAccount(account);

        public void SaveTransaction(Transaction transaction)
        {
            using var conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO Transactions 
                (DateTime, AccountNumber, AccountType, TransactionType, Amount) 
                VALUES (@dt,@n,@at,@tt,@am)";
            cmd.Parameters.AddWithValue("@dt", transaction.Date);
            cmd.Parameters.AddWithValue("@n", transaction.AccountNumber);
            cmd.Parameters.AddWithValue("@at", transaction.AccountType);
            cmd.Parameters.AddWithValue("@tt", transaction.TransactionType);
            cmd.Parameters.AddWithValue("@am", transaction.Amount);
            cmd.ExecuteNonQuery();
        }

        public List<Transaction> GetTransactions(int accountNumber)
        {
            var list = new List<Transaction>();
            using var conn = new SqlConnection(DbHelper.ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT DateTime, AccountNumber, AccountType, TransactionType, Amount 
                                FROM Transactions WHERE AccountNumber=@n ORDER BY DateTime";
            cmd.Parameters.AddWithValue("@n", accountNumber);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                list.Add(new Transaction
                {
                    Date = rdr.GetDateTime(0),
                    AccountNumber = rdr.GetInt32(1),
                    AccountType = rdr.GetString(2),
                    TransactionType = rdr.GetString(3),
                    Amount = rdr.GetDecimal(4)
                });
            }
            return list;
        }
    }
}
