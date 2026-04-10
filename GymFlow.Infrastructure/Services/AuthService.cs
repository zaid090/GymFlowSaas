using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GymFlow.Application.DTOs.Auth;
using GymFlow.Application.Interfaces;
using GymFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace GymFlow.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly GymFlowDbContext _dbContext;
    private readonly IConfiguration _configuration;

    public AuthService(GymFlowDbContext dbContext, IConfiguration configuration)
    {
        _dbContext = dbContext;
        _configuration = configuration;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.TenantId == request.TenantId &&
                x.Email == request.Email &&
                x.IsActive,
                cancellationToken);

        if (user is null)
        {
            return null;
        }

        if (!string.Equals(user.PasswordHash, request.Password, StringComparison.Ordinal))
        {
            return null;
        }

        var jwtSettings = _configuration.GetSection("Jwt");
        var issuer = jwtSettings["Issuer"] ?? "GymFlow";
        var audience = jwtSettings["Audience"] ?? "GymFlow.Client";
        var key = jwtSettings["Key"] ?? throw new InvalidOperationException("JWT key is missing.");
        var expiryMinutes = int.TryParse(jwtSettings["ExpiryMinutes"], out var parsed) ? parsed : 60;

        var expires = DateTime.UtcNow.AddMinutes(expiryMinutes);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new("tenantId", user.TenantId.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Role, user.Role)
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var tokenDescriptor = new JwtSecurityToken(
            issuer,
            audience,
            claims,
            expires: expires,
            signingCredentials: credentials);

        var token = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);

        return new LoginResponseDto
        {
            AccessToken = token,
            ExpiresAtUtc = expires,
            FullName = user.FullName,
            Role = user.Role
        };
    }
}
