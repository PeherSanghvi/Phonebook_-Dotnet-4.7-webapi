using BCrypt.Net;

namespace Phonebook.API.Helpers
{
    public static class PasswordHelper
    {
        // Work factor 12 matches the Python bcrypt default used in the FastAPI backend.
        private const int WorkFactor = 12;

        public static string HashPassword(string plainText)
        {
            return BCrypt.Net.BCrypt.HashPassword(plainText, WorkFactor);
        }

        public static bool VerifyPassword(string plainText, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(plainText, hash);
        }
    }
}
