using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Auth;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Logging; 

namespace QuitQEcommerce.Services
{
    public class TokenService : ITokenService
    {
        private readonly string _secretKey;
        private readonly IConfiguration _configuration;
        private readonly ILogger<TokenService> _logger; 

        public TokenService(IConfiguration configuration, ILogger<TokenService> logger) 
        {
            _configuration = configuration;
            _secretKey = configuration["JWT:SecretKey"] ?? throw new ArgumentNullException("JWT secret key not configured.");
            _logger = logger; 
        }

        public string GenerateToken(TokenUser user)
        {
            _logger.LogInformation("GenerateToken(TokenUser) called for user: {Username}", user.Username); 

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Username),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            return BuildToken(claims);
        }

        public string GenerateToken(User user)
        {
            _logger.LogInformation("GenerateToken(User) called for user: {UserName} (ID: {UserId})", user.UserName, user.UserId); 

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.UserName)
            };

            if (user.UserRoles != null)
            {
                _logger.LogInformation("User {UserName} has {RoleCount} UserRole entries.", user.UserName, user.UserRoles.Count); 
                foreach (var userRole in user.UserRoles)
                {
                    _logger.LogInformation("Processing UserRole: UserId={UserId}, RoleId={RoleId}", userRole.UserId, userRole.RoleId); 

                    if (userRole.Role == null)
                    {
                        _logger.LogError("ERROR: userRole.Role is NULL for UserRole: UserId={UserId}, RoleId={RoleId}. This usually means the related Role entity was not loaded or does not exist.", userRole.UserId, userRole.RoleId);
                        throw new InvalidOperationException($"Role navigation property is null for UserRole UserId={userRole.UserId}, RoleId={userRole.RoleId}. Check DB seeding for roles or EF Core relationship configuration.");
                    }
                    else if (string.IsNullOrEmpty(userRole.Role.RoleName))
                    {
                        _logger.LogError("ERROR: userRole.Role.RoleName is NULL or empty for UserRole: UserId={UserId}, RoleId={RoleId}.", userRole.UserId, userRole.RoleId);
                        throw new InvalidOperationException($"RoleName is null or empty for UserRole UserId={userRole.UserId}, RoleId={userRole.RoleId}. Check DB seeding for roles.");
                    }
                    else
                    {
                        claims.Add(new Claim(ClaimTypes.Role, userRole.Role.RoleName));
                        _logger.LogInformation("Added role claim: {RoleName}", userRole.Role.RoleName);
                    }
                }
            }
            else
            {
                _logger.LogWarning("UserRoles collection is NULL for user {UserName} (ID: {UserId}). No roles will be added.", user.UserName, user.UserId); 
            }

            return BuildToken(claims);
        }

        private string BuildToken(List<Claim> claims)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddDays(7),
                SigningCredentials = creds,
                Issuer = _configuration["JWT:Issuer"], 
                Audience = _configuration["JWT:Audience"] 
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}