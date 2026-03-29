using Domain.Shared.Exceptions;
using Domain.Shared.Utils;
using System.Text.RegularExpressions;

namespace Domain.Shared.ValueObjects
{
    public partial record Name
    {
        public string Value { get; }

        private const string Pattern = @"^([a-zA-ZáéíóúÁÉÍÓÚñÑ]+ ?){1,5}$";

        private Name(string value) => Value = value;

        public static Name Create(string value, string fieldType)
        {
            value = value.Trim();

            value = StringUtils.NormalizeCapitalize(value);

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new EmptyFieldException(fieldType);
            }

            if (Regex.IsMatch(value, @"\d"))
            {
                throw new ValueObjectValidationException($"El campo {fieldType} no puede contener números.");
            }

            if (!FullNameRegex().IsMatch(value))
            {
                throw new ValueObjectValidationException($"El campo {fieldType} solo puede contener una o dos palabras.");
            }
            return new Name(value);
        }

        [GeneratedRegex(Pattern)]
        private static partial Regex FullNameRegex();
    }
}
