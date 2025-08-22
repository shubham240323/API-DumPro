using System;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace DemoApiProject.Security
{
    public static class JwtValidator
    {
        private static string Secret => ConfigurationManager.AppSettings["JwtSecret"];
        private static string Issuer => ConfigurationManager.AppSettings["JwtIssuer"];
        private static string Audience => ConfigurationManager.AppSettings["JwtAudience"];

        public static bool TryValidateToken(string token, out ClaimsPrincipal principal, out string error)
        {
            principal = null;
            error = null;

            try
            {
                if (string.IsNullOrWhiteSpace(token))
                {
                    error = "Token is empty.";
                    return false;
                }

                var handler = new JwtSecurityTokenHandler();
                if (!handler.CanReadToken(token))
                {
                    error = "Malformed token.";
                    return false;
                }

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secret));

                var parameters = new TokenValidationParameters
                {
                    ValidIssuer = Issuer,
                    ValidAudience = Audience,
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = key,
                    ValidateLifetime = true,
                    // allow small clock skew to avoid 'expired' on boundary
                    ClockSkew = TimeSpan.FromMinutes(2),
                    NameClaimType = ClaimTypes.Name,
                    RoleClaimType = ClaimTypes.Role
                };

                SecurityToken validatedToken;
                principal = handler.ValidateToken(token, parameters, out validatedToken);
                return true;
            }
            catch (SecurityTokenExpiredException)
            {
                error = "Token expired.";
                return false;
            }
            catch (SecurityTokenValidationException ex)
            {
                error = "Token validation failed: " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                error = "Unexpected error: " + ex.Message;
                return false;
            }
        }
    }
}
