using Microsoft.Data.SqlClient;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BankManagementSystem.Utils
{
    public static class DbHelper
    {
        public static string ConnectionString =>
"Data Source=7BEFE581AA0F5D0\\SQLEXPRESS;Initial Catalog = BankManagementSystem; Integrated Security = True; Trust Server Certificate=True";
        public static void EnsureSchema()
        {
            using var conn = new SqlConnection(ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Accounts' and xtype='U')
BEGIN
    CREATE TABLE Accounts (
        AccountNumber INT PRIMARY KEY,
        Name NVARCHAR(200) NOT NULL,
        DOB DATE NOT NULL,
        PAN NVARCHAR(20) NOT NULL UNIQUE,
        AccountType NVARCHAR(20) NOT NULL,
        Balance DECIMAL(18,2) NOT NULL
    );
END

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Transactions' and xtype='U')
BEGIN
    CREATE TABLE Transactions (
        Id INT IDENTITY PRIMARY KEY,
        DateTime DATETIME2 NOT NULL,
        AccountNumber INT NOT NULL,
        AccountType NVARCHAR(20) NOT NULL,
        TransactionType NVARCHAR(50) NOT NULL,
        Amount DECIMAL(18,2) NOT NULL,
        CONSTRAINT FK_Tx_Account FOREIGN KEY (AccountNumber) REFERENCES Accounts(AccountNumber)
    );
END";
            cmd.ExecuteNonQuery();
        }
    }
}
