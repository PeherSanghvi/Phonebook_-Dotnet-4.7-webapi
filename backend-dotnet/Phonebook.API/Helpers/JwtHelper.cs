using System;
using System.Collections.Generic;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Phonebook.API.Helpers
{
    public static class JwtHelper
    {
        private static readonly string SecretKey =
            ConfigurationManager.AppSettings["Jwt:SecretKey"];
        private static readonly string Issuer =
            ConfigurationManager.AppSettings["Jwt:Issuer"];
        private static readonly string Audience =
            ConfigurationManager.AppSettings["Jwt:Audience"];
        private static readonly int ExpireMinutes =
            int.Parse(ConfigurationManager.AppSettings["Jwt:AccessTokenExpireMinutes"] ?? "1440");

        public static SymmetricSecurityKey GetSecurityKey()
        {
            return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));
        }

        public static string CreateAccessToken(string username)
        {
            var key         = GetSecurityKey();
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat,
                    DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                    ClaimValueTypes.Integer64),
            };

            var token = new JwtSecurityToken(
                issuer:             Issuer,
                audience:           Audience,
                claims:             claims,
                notBefore:          DateTime.UtcNow,
                expires:            DateTime.UtcNow.AddMinutes(ExpireMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public static TokenValidationParameters GetValidationParameters()
        {
            return new TokenValidationParameters
            {
                ValidateIssuer           = true,
                ValidIssuer              = Issuer,
                ValidateAudience         = true,
                ValidAudience            = Audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey         = GetSecurityKey(),
                ValidateLifetime         = true,
                ClockSkew                = TimeSpan.Zero,
            };
        }

        /// <summary>
        /// Validates a raw Bearer token string and returns the username claim ("sub"),
        /// or null if the token is invalid / expired.
        /// </summary>
        public static string ValidateTokenAndGetUsername(string token)
        {
            try
            {
                var handler    = new JwtSecurityTokenHandler();
                var principal  = handler.ValidateToken(
                    token,
                    GetValidationParameters(),
                    out _);

                return principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                    ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            }
            catch
            {
                return null;
            }
        }
    }
}
