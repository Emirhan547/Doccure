using Doccure.Observability;
using Doccure.ReviewService.Settings;
using Doccure.Shared.Security;
using Microsoft.Extensions.Options;

namespace Doccure.ReviewService.Extensions
{
    public static class ReviewServiceRegistration
    {
        public static IServiceCollection AddReviewServiceExt(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDoccureJwtAuthentication(configuration);
            services.AddDoccureMongoHealthCheck(configuration);
            services.Configure<DatabaseSettings>(configuration.GetSection("DatabaseSettingsKey"));
            services.AddSingleton<IDatabaseSettings>(sp => sp.GetRequiredService<IOptions<DatabaseSettings>>().Value);
            services.AddScoped<Services.ReviewServices.IReviewService, Services.ReviewServices.ReviewService>();
            return services;
        }
    }
}
