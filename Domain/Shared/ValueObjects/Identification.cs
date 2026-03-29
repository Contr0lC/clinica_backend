using Domain.Shared.Exceptions;

namespace Domain.Shared.ValueObjects
{
    public partial record Identification
    {
        public string Value { get; }

        private Identification(string value) => Value = value;

        public static Identification Create(string value)
        {
            value = value.Trim();

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new EmptyFieldException("cédula");
            }

            if (!IsAllDigits(value))
            {
                throw new ValueObjectValidationException("El campo cédula solo puede contener dígitos.");
            }

            if (value.Length != 10 || !IsValidEcuadorianId(value))
            {
                throw new ValueObjectValidationException("El campo cédula es un número inválido.");
            }

            return new Identification(value);
        }

        private static bool IsValidEcuadorianId(string cedula)
        {
            var digits = new int[10];

            for (int i = 0; i < 10; i++)
            {
                if (!int.TryParse(cedula[i].ToString(), out digits[i]))
                    return false;
            }

            int provinceCode = int.Parse(cedula.Substring(0, 2));
            if (provinceCode < 1 || provinceCode > 24 && provinceCode != 30)
                return false;

            if (digits[2] < 0 || digits[2] > 6)
                return false;

            int sumOdd = 0, sumEven = 0;
            for (int i = 0; i < 9; i += 2)
            {
                int result = digits[i] * 2;
                if (result > 9) result -= 9;
                sumOdd += result;
            }

            for (int i = 1; i < 8; i += 2)
            {
                sumEven += digits[i];
            }

            int totalSum = sumOdd + sumEven;
            int nextTen = (totalSum + 9) / 10 * 10;
            int verifier = nextTen - totalSum;

            return verifier == digits[9];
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
    }
}
