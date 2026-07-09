using System;
using System.Data.Entity;
using System.Linq;
using Phonebook.API.Data;
using Phonebook.API.DTOs;
using Phonebook.API.Helpers;
using Phonebook.API.Models;

namespace Phonebook.API.Services
{
    public class AuthService
    {
        private readonly PhonebookContext _db;

        public AuthService(PhonebookContext db)
        {
            _db = db;
        }

        // ── Register ──────────────────────────────────────────────────────────

        /// <summary>
        /// Creates a new user account and returns a JWT token response.
        /// Throws InvalidOperationException (prefixed "409:") on duplicate email/username.
        /// </summary>
        public TokenResponse Register(RegisterRequest req)
        {
            var emailLower    = req.Email.ToLower().Trim();
            var usernameLower = req.Username.ToLower().Trim();

            if (_db.Users.Any(u => u.Email == emailLower))
                throw new InvalidOperationException(
                    "409: An account with this email already exists.");

            if (_db.Users.Any(u => u.Username == usernameLower))
                throw new InvalidOperationException(
                    "409: This username is already taken.");

            var user = new User
            {
                FullName       = req.FullName.Trim(),
                Email          = emailLower,
                Username       = usernameLower,
                HashedPassword = PasswordHelper.HashPassword(req.Password),
                CreatedAt      = DateTime.UtcNow,
            };

            _db.Users.Add(user);
            _db.SaveChanges();

            return BuildTokenResponse(user);
        }

        // ── Login ─────────────────────────────────────────────────────────────

        /// <summary>
        /// Authenticates by username or email + password.
        /// Throws UnauthorizedAccessException on invalid credentials.
        /// </summary>
        public TokenResponse Login(LoginRequest req)
        {
            var identifier = req.UsernameOrEmail.Trim().ToLower();

            var user = _db.Users.FirstOrDefault(u =>
                u.Username == identifier || u.Email == identifier);

            if (user == null || !PasswordHelper.VerifyPassword(req.Password, user.HashedPassword))
                throw new UnauthorizedAccessException(
                    "Invalid credentials. Please check your username/email and password.");

            return BuildTokenResponse(user);
        }

        // ── Get current user by username claim ────────────────────────────────

        public User GetByUsername(string username)
        {
            return _db.Users.FirstOrDefault(u => u.Username == username);
        }

        // ── Private helpers ───────────────────────────────────────────────────

        private TokenResponse BuildTokenResponse(User user)
        {
            return new TokenResponse
            {
                AccessToken = JwtHelper.CreateAccessToken(user.Username),
                TokenType   = "bearer",
                User        = MapToDto(user),
            };
        }

        public static UserDto MapToDto(User user)
        {
            return new UserDto
            {
                Id        = user.Id,
                FullName  = user.FullName,
                Email     = user.Email,
                Username  = user.Username,
                CreatedAt = user.CreatedAt,
            };
        }
    }
}
