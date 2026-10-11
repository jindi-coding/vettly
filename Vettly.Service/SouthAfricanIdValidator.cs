// <copyright file="SouthAfricanIdValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Vettly.Interface.Services;

    internal sealed class SouthAfricanIdValidator : ISouthAfricanIdValidator
    {
        public SouthAfricanIdValidationResult Validate(string? idNumber)
        {
            var normalized = new string((idNumber ?? string.Empty).Where(char.IsDigit).ToArray());
            var errors = new List<string>();
            DateTime? dateOfBirth = null;
            var gender = string.Empty;
            var citizenship = string.Empty;

            if (normalized.Length != 13)
            {
                errors.Add("South African ID number must contain exactly 13 digits.");
            }

            if (normalized.Length == 13)
            {
                dateOfBirth = ParseDateOfBirth(normalized[..6], errors);
                gender = int.TryParse(normalized.Substring(6, 4), out var genderSequence) && genderSequence >= 5000
                    ? "Male"
                    : "Female";
                citizenship = normalized[10] switch
                {
                    '0' => "SouthAfricanCitizen",
                    '1' => "PermanentResident",
                    _ => string.Empty,
                };

                if (string.IsNullOrWhiteSpace(citizenship))
                {
                    errors.Add("South African ID citizenship digit must be 0 or 1.");
                }

                if (!PassesLuhn(normalized))
                {
                    errors.Add("South African ID checksum is invalid.");
                }
            }

            return new SouthAfricanIdValidationResult(
                errors.Count == 0,
                normalized,
                dateOfBirth,
                gender,
                citizenship,
                errors);
        }

        private static DateTime? ParseDateOfBirth(string datePart, List<string> errors)
        {
            if (!int.TryParse(datePart[..2], out var year) ||
                !int.TryParse(datePart.Substring(2, 2), out var month) ||
                !int.TryParse(datePart.Substring(4, 2), out var day))
            {
                errors.Add("South African ID birth date is invalid.");
                return null;
            }

            var currentYearTwoDigits = DateTime.UtcNow.Year % 100;
            var century = year <= currentYearTwoDigits ? 2000 : 1900;

            try
            {
                var date = new DateTime(century + year, month, day);
                if (date > DateTime.UtcNow.Date)
                {
                    errors.Add("South African ID birth date cannot be in the future.");
                    return null;
                }

                return date;
            }
            catch (ArgumentOutOfRangeException)
            {
                errors.Add("South African ID birth date is invalid.");
                return null;
            }
        }

        private static bool PassesLuhn(string value)
        {
            var sum = 0;
            var alternate = false;

            for (var index = value.Length - 1; index >= 0; index--)
            {
                var digit = value[index] - '0';
                if (alternate)
                {
                    digit *= 2;
                    if (digit > 9)
                    {
                        digit -= 9;
                    }
                }

                sum += digit;
                alternate = !alternate;
            }

            return sum % 10 == 0;
        }
    }
}
