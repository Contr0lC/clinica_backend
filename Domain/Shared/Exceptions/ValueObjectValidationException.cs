namespace Domain.Shared.Exceptions
{
    public class ValueObjectValidationException : DomainValidationException
    {
        public ValueObjectValidationException(string message) : base(message) { }
    }
}
