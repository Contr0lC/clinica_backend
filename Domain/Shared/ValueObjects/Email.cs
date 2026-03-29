using Domain.Shared.Exceptions;
using System.Text.RegularExpressions;

namespace Domain.Shared.ValueObjects
{
    public partial record Email
    {
        public string Value { get; }

        private const string Pattern = @"^[a-zA-Z0-9._%-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

        private Email(string value) => Value = value;

        public static Email Create(string value)
        {
            value = value.Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new EmptyFieldException("correo electrónico");
            }

            if (!EmailRegex().IsMatch(value))
            {
                throw new ValueObjectValidationException("El campo correo electrónico tiene un formato inválido.");
            }

            return new Email(value);
        }

        [GeneratedRegex(Pattern)]
        private static partial Regex EmailRegex();
    }
}
