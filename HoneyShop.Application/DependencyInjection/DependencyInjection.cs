using Microsoft.Extensions.DependencyInjection;


namespace HoneyShop.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Đăng ký các service của Application Layer tại đây
            // Ví dụ:
            // services.AddScoped<IProductService, ProductService>();
            return services;
        }
    }
}
