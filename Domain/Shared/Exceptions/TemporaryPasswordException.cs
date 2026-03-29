namespace Domain.Shared.Exceptions
{
    public class TemporaryPasswordException : DomainValidationException
    {
        public string Token { get; }

        public TemporaryPasswordException(string message, string token) : base(message)
        {
            Token = token;
        }
    }
}
