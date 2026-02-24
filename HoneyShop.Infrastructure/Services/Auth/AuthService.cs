


using HoneyShop.Application.DTOs.Auth;
using HoneyShop.Application.Interfaces.Auth;
using HoneyShop.Domain.Entities;
using HoneyShop.Infrastructure.Persistence;
using HoneyShop.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace HoneyShop.Infrastructure.Services.Auth
{

    public class AuthService : IAuthService
    {
        private readonly HoneyShopDbContext _db;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenService _jwt;
        private readonly IConfiguration _config;

        public AuthService(
            HoneyShopDbContext db,
            IPasswordHasher passwordHasher,
            IJwtTokenService jwt,
            IConfiguration config)
        {
            _db = db;
            _passwordHasher = passwordHasher;
            _jwt = jwt;
            _config = config;
        }

        public async Task RegisterAsync(RegisterRequest request, CancellationToken ct = default)
        {
            var normalizedEmail = request.Email.Trim().ToUpperInvariant();

            var exists = await _db.Users.AnyAsync(u => u.NormalizedEmail == normalizedEmail, ct);
            if (exists)
                throw new InvalidOperationException("Email already exists.");

            var (hash, salt) = _passwordHasher.HashPassword(request.Password);

            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = request.Email.Trim(),
                NormalizedEmail = normalizedEmail,
                PasswordHash = hash,
                PasswordSalt = salt,
                FullName = request.FullName.Trim(),
                Role = "Customer",
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync(ct);
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request, string? ipAddress, CancellationToken ct = default)
        {
            var normalizedEmail = request.Email.Trim().ToUpperInvariant();

            var user = await _db.Users
                .Include(u => u.RefreshTokens)
                .FirstOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail, ct);

            // Tránh lộ thông tin: email không tồn tại hay sai pass
            if (user == null || !user.IsActive)
                throw new UnauthorizedAccessException("Invalid credentials.");

            var ok = _passwordHasher.Verify(request.Password, user.PasswordHash, user.PasswordSalt);
            if (!ok)
                throw new UnauthorizedAccessException("Invalid credentials.");

            user.LastLoginUtc = DateTime.UtcNow;

            // Generate access token
            var (accessToken, accessExp) = _jwt.GenerateAccessToken(user);

            // Generate refresh token raw + store hash
            var refreshRaw = RefreshTokenGenerator.GenerateRawToken();
            var refreshHash = RefreshTokenGenerator.HashToken(refreshRaw);

            var refreshDays = int.Parse(_config["Jwt:RefreshTokenExpirationDays"] ?? "7");
            var refreshExp = DateTime.UtcNow.AddDays(refreshDays);

            var refresh = new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                TokenHash = refreshHash,
                ExpiresAtUtc = refreshExp,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedByIp = ipAddress
            };

            _db.RefreshTokens.Add(refresh);
            await _db.SaveChangesAsync(ct);

            return new AuthResponse(accessToken, accessExp, refreshRaw, refreshExp);
        }

        public async Task<AuthResponse> RefreshAsync(RefreshRequest request, string? ipAddress, CancellationToken ct = default)
        {
            var incomingRaw = request.RefreshToken;
            var incomingHash = RefreshTokenGenerator.HashToken(incomingRaw);

            // Tìm refresh token trong DB
            var token = await _db.RefreshTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.TokenHash == incomingHash, ct);

            if (token == null || token.RevokedAtUtc != null || token.ExpiresAtUtc <= DateTime.UtcNow)
                throw new UnauthorizedAccessException("Invalid refresh token.");

            if (!token.User.IsActive)
                throw new UnauthorizedAccessException("User inactive.");

            // ROTATION: revoke token cũ
            token.RevokedAtUtc = DateTime.UtcNow;

            // tạo refresh token mới
            var newRefreshRaw = RefreshTokenGenerator.GenerateRawToken();
            var newRefreshHash = RefreshTokenGenerator.HashToken(newRefreshRaw);

            var refreshDays = int.Parse(_config["Jwt:RefreshTokenExpirationDays"] ?? "7");
            var newRefreshExp = DateTime.UtcNow.AddDays(refreshDays);

            var newToken = new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = token.UserId,
                TokenHash = newRefreshHash,
                ExpiresAtUtc = newRefreshExp,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedByIp = ipAddress
            };

            _db.RefreshTokens.Add(newToken);

            // Cấp access token mới
            var (accessToken, accessExp) = _jwt.GenerateAccessToken(token.User);

            await _db.SaveChangesAsync(ct);

            return new AuthResponse(accessToken, accessExp, newRefreshRaw, newRefreshExp);
        }

        public async Task LogoutAsync(string refreshToken, CancellationToken ct = default)
        {
            var hash = RefreshTokenGenerator.HashToken(refreshToken);

            var token = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash, ct);
            if (token == null) return;

            token.RevokedAtUtc = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
        }
    }
}
