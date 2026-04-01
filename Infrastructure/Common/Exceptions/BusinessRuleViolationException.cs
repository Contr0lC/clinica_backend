namespace Infrastructure.Common.Exceptions
{
    public class BusinessRuleViolationException : DomainValidationException
    {
        public BusinessRuleViolationException(string message) : base(message) { }
    }
}
