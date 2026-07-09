using System.ComponentModel.DataAnnotations;

namespace Phonebook.API.Helpers
{
    public static class EmailValidator
    {
        private static readonly EmailAddressAttribute _attr = new EmailAddressAttribute();

        /// <summary>
        /// Returns true when <paramref name="email"/> is a well-formed e-mail address.
        /// Null / empty values are considered valid (field is optional).
        /// </summary>
        public static bool IsValid(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return true;

            return _attr.IsValid(email);
        }

        /// <summary>
        /// Throws <see cref="System.ArgumentException"/> when the address is malformed.
        /// </summary>
        public static void Validate(string email)
        {
            if (!IsValid(email))
                throw new System.ArgumentException(
                    $"'{email}' is not a valid e-mail address.");
        }
    }
}
