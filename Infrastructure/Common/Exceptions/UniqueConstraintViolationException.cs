namespace Infrastructure.Common.Exceptions
{
    public class UniqueConstraintViolationException : DomainValidationException
    {
        public UniqueConstraintViolationException(string fieldName)
            : base($"El campo {fieldName} tiene un valor ya registrado.") { }
    }
}
