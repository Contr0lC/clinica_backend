using Domain.Shared.Exceptions;
using System.Text.RegularExpressions;

namespace Domain.Shared.ValueObjects
{
    public partial record Phone
    {
        public string Value { get; }

        private const string Pattern = @"^09\d{8}$";

        private const int Length = 10;

        private Phone(string value) => Value = value;

        public static Phone Create(string value)
        {
            value = value.Trim();

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new EmptyFieldException("teléfono");
            }

            if (!IsAllDigits(value))
            {
                throw new ValueObjectValidationException("El campo teléfono solo puede contener dígitos.");
            }

            if (value.Length != Length)
            {
                throw new ValueObjectValidationException("El campo teléfono debe tener exactamente 10 dígitos.");
            }

            if (!PhoneRegex().IsMatch(value))
            {
                throw new ValueObjectValidationException("El campo teléfono debe comenzar con 09.");
            }

            return new Phone(value);
        }

        private static bool IsAllDigits(string value)
        {
            foreach (char c in value)
            {
                if (!char.IsDigit(c))
                {
                    return false;
                }
            }
            return true;
        }

        [GeneratedRegex(Pattern)]
        private static partial Regex PhoneRegex();
    }
}
