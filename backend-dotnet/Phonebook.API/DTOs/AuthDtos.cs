using System;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace Phonebook.API.DTOs
{
    // ── Register ─────────────────────────────────────────────────────────────

    public class RegisterRequest
    {
        [JsonProperty("fullName")]
        [Required]
        [StringLength(255, MinimumLength = 2)]
        public string FullName { get; set; }

        [JsonProperty("email")]
        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; set; }

        [JsonProperty("username")]
        [Required]
        [StringLength(50, MinimumLength = 3)]
        [RegularExpression(@"^[a-zA-Z0-9_]+$",
            ErrorMessage = "Username may only contain letters, digits, and underscores.")]
        public string Username { get; set; }

        [JsonProperty("password")]
        [Required]
        [StringLength(72, MinimumLength = 8)]
        public string Password { get; set; }

        [JsonProperty("confirmPassword")]
        [Required]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; }
    }

    // ── Login ─────────────────────────────────────────────────────────────────

    public class LoginRequest
    {
        // Accept both "usernameOrEmail" (camelCase default) and the field as-is
        [JsonProperty("usernameOrEmail")]
        [Required]
        public string UsernameOrEmail { get; set; }

        [JsonProperty("password")]
        [Required]
        public string Password { get; set; }
    }

    // ── Responses ─────────────────────────────────────────────────────────────

    public class UserDto
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("fullName")]
        public string FullName { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("createdAt")]
        public DateTime CreatedAt { get; set; }
    }

    public class TokenResponse
    {
        [JsonProperty("accessToken")]
        public string AccessToken { get; set; }

        [JsonProperty("tokenType")]
        public string TokenType { get; set; } = "bearer";

        [JsonProperty("user")]
        public UserDto User { get; set; }
    }
}
