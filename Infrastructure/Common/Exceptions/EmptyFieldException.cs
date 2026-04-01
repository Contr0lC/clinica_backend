namespace Infrastructure.Common.Exceptions
{
    public class EmptyFieldException : DomainValidationException
    {
        public EmptyFieldException(string fieldName) : base($"El campo {fieldName} es obligatorio.") { }
    }
}
