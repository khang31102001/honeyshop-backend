using HoneyShop.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoneyShop.Application.Interfaces.Auth
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterRequest request, CancellationToken ct = default);

        Task<AuthResponse> LoginAsync(LoginRequest request, string? ipAddress, CancellationToken ct = default);

        Task<AuthResponse> RefreshAsync(RefreshRequest request, string? ipAddress, CancellationToken ct = default);

        Task LogoutAsync(string refreshToken, CancellationToken ct = default);
    }
}
