using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SafeVault.Data;
using SafeVault.Models;

namespace SafeVault.Services
{
    public class TokenService : ITokenService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;

        public TokenService(ApplicationDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<(string accessToken, string refreshToken)> CreateTokensAsync(
            ApplicationUser user,
            string ipAddress)
        {
            var jwtSection = _config.GetSection("Jwt");
            var signingKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSection["SigningKey"]!));

            var creds = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

            var now = DateTime.UtcNow;
            var accessTokenLifetimeMinutes = int.Parse(jwtSection["AccessTokenLifetimeMinutes"] ?? "5");

            // claims base: sub, name, roles
            var userRoles = await _context.UserRoles
                .Where(ur => ur.UserId == user.Id)
                .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name!)
                .ToListAsync();

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id),
                new(JwtRegisteredClaimNames.UniqueName, user.UserName ?? ""),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            claims.AddRange(userRoles.Select(role => new Claim(ClaimTypes.Role, role)));

            var tokenDescriptor = new JwtSecurityToken(
                issuer: jwtSection["Issuer"],
                audience: jwtSection["Audience"],
                claims: claims,
                notBefore: now,
                expires: now.AddMinutes(accessTokenLifetimeMinutes), // short-lived
                signingCredentials: creds
            );

            var accessToken = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);

            // Refresh token long-lived
            var refreshToken = GenerateRefreshToken(ipAddress);
            refreshToken.UserId = user.Id;

            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();

            return (accessToken, refreshToken.Token);
        }

        public async Task<(string accessToken, string refreshToken)?> RefreshTokensAsync(
            string refreshToken,
            string ipAddress)
        {
            var token = await _context.RefreshTokens
                .Include(rt => rt.User)
                .SingleOrDefaultAsync(rt => rt.Token == refreshToken);

            if (token == null || !token.IsActive || token.User == null)
                return null;

            token.RevokedAt = DateTime.UtcNow;
            token.RevokedByIp = ipAddress;

            var newRefreshToken = GenerateRefreshToken(ipAddress);
            newRefreshToken.UserId = token.UserId;
            token.ReplacedByToken = newRefreshToken.Token;

            _context.RefreshTokens.Add(newRefreshToken);
            await _context.SaveChangesAsync();

            return await CreateTokensAsync(token.User, ipAddress);
        }

        private RefreshToken GenerateRefreshToken(string ipAddress)
        {
            var jwtSection = _config.GetSection("Jwt");
            var refreshTokenLifetimeDays = int.Parse(jwtSection["RefreshTokenLifetimeDays"] ?? "7");

            var randomBytes = RandomNumberGenerator.GetBytes(64);
            var token = Convert.ToBase64String(randomBytes);

            return new RefreshToken
            {
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddDays(refreshTokenLifetimeDays),
                CreatedAt = DateTime.UtcNow,
                CreatedByIp = ipAddress
            };
        }
    }
}
