namespace BankManagementSystem.Exceptions
{
    public class UnderAgeException : Exception
    {
        public UnderAgeException(string message) : base(message) { }
    }
}
