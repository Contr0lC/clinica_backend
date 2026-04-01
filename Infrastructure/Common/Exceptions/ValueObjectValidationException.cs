namespace Infrastructure.Common.Exceptions
{
    public class ValueObjectValidationException : DomainValidationException
    {
        public ValueObjectValidationException(string message) : base(message) { }
    }
}
