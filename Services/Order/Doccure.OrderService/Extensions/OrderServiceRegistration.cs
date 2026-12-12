using Doccure.OrderService.Context;
using Doccure.Shared.Security;
using Doccure.OrderService.Services.OrderDetailServices;
using Doccure.OrderService.Services.OrderServices;
using Microsoft.EntityFrameworkCore;

namespace Doccure.OrderService.Extensions
{
    public static class OrderServiceRegistration
    {
        public static IServiceCollection AddOrderServiceExt(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDoccureJwtAuthentication(configuration);
            services.AddDbContext<OrderContext>(options =>
            {
                options.UseMySql(configuration.GetConnectionString("DefaultConnection"),
                ServerVersion.AutoDetect(configuration.GetConnectionString("DefaultConnection")));
            });
            services.AddScoped<IOrderService, Services.OrderServices.OrderService>();
            services.AddScoped<IOrderDetailService, OrderDetailService>();
            return services;
        }
    }
}
