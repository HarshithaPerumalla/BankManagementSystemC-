
using System.Text.Json;
using System.Text.Json.Serialization;
using BankManagementSystem.Models;

namespace BankManagementSystem.Utils
{
    public class BankAccountConverter : JsonConverter<BankAccount>
    {
        public override BankAccount? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var doc = JsonDocument.ParseValue(ref reader);
            var root = doc.RootElement;

            var accountType = root.GetProperty("AccountType").GetString();
            var accountNumber = root.GetProperty("AccountNumber").GetInt32();
            var name = root.GetProperty("Name").GetString()!;
            var dob = root.GetProperty("DOB").GetDateTime();
            var pan = root.GetProperty("PAN").GetString()!;
            var balance = root.GetProperty("Balance").GetDecimal();

            BankAccount acc = accountType switch
            {
                "Savings" => new SavingsAccount(accountNumber, name, dob, pan),
                "Current" => new CurrentAccount(accountNumber, name, dob, pan),
                _ => throw new JsonException("Unknown account type")
            };

            acc.Balance = balance;
            return acc;
        }

        public override void Write(Utf8JsonWriter writer, BankAccount value, JsonSerializerOptions options)
        {
            JsonSerializer.Serialize(writer, (object)value, value.GetType(), options);
        }
    }
}
