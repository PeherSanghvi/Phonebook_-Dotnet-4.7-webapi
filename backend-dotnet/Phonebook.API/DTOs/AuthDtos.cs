using System;
using System.ComponentModel.DataAnnotations;

namespace Phonebook.API.DTOs
{
    // ── Register ─────────────────────────────────────────────────────────────

    public class RegisterRequest
    {
        [Required]
        [StringLength(255, MinimumLength = 2)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 3)]
        [RegularExpression(@"^[a-zA-Z0-9_]+$",
            ErrorMessage = "Username may only contain letters, digits, and underscores.")]
        public string Username { get; set; }

        [Required]
        [StringLength(72, MinimumLength = 8)]
        public string Password { get; set; }

        [Required]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; }
    }

    // ── Login ─────────────────────────────────────────────────────────────────

    public class LoginRequest
    {
        [Required]
        public string UsernameOrEmail { get; set; }

        [Required]
        public string Password { get; set; }
    }

    // ── Responses ─────────────────────────────────────────────────────────────

    public class UserDto
    {
        public int    Id        { get; set; }
        public string FullName  { get; set; }
        public string Email     { get; set; }
        public string Username  { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class TokenResponse
    {
        public string  AccessToken { get; set; }
        public string  TokenType   { get; set; } = "bearer";
        public UserDto User        { get; set; }
    }
}
