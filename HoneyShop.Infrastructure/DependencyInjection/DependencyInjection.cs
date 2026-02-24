using HoneyShop.Application.Interfaces.Auth;
using HoneyShop.Infrastructure.Persistence;
using HoneyShop.Infrastructure.Security;
using HoneyShop.Infrastructure.Services.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HoneyShop.Infrastructure.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<HoneyShopDbContext>(optoins =>
                 optoins.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            services.AddScoped<IPasswordHasher, PasswordHasherPBKDF2>();
            services.AddScoped<IJwtTokenService, JwtTokenService>();
            services.AddScoped<IAuthService, AuthService>();


            return services;
        }
    }
}
