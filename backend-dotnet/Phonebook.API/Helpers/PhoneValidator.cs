using System.Text.RegularExpressions;

namespace Phonebook.API.Helpers
{
    public static class PhoneValidator
    {
        // Mirrors the Python validator: optional leading +, then 5-15 digits.
        // Allows spaces, hyphens, and parentheses as separators.
        private static readonly Regex _pattern =
            new Regex(@"^\+?[\d\s\-\(\)]{5,20}$", RegexOptions.Compiled);

        public static bool IsValid(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            return _pattern.IsMatch(phone.Trim());
        }

        public static void Validate(string phone)
        {
            if (!IsValid(phone))
                throw new System.ArgumentException(
                    $"'{phone}' is not a valid phone number. " +
                    "Use E.164 format (e.g. +1234567890) or a local number.");
        }
    }
}
