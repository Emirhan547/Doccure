using Doccure.Observability;
using Doccure.SearchService.Context;
using Doccure.Shared.Security;
using Elastic.Clients.Elasticsearch;
using Microsoft.EntityFrameworkCore;

namespace Doccure.SearchService.Extensions
{
    public static class SearchServiceRegistration
    {
        public static IServiceCollection AddSearchServiceExt(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDoccureJwtAuthentication(configuration);
            services.AddDbContext<SearchDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("SqlServer")));

            var elasticsearchUrl = configuration["Elasticsearch:Url"];

            var settings = new ElasticsearchClientSettings(
                new Uri(elasticsearchUrl!)
            );

            var client = new ElasticsearchClient(settings);

            services.AddSingleton(client);
            services.AddDoccureDbContextHealthCheck<SearchDbContext>("sqlserver");
            services.AddDoccureElasticsearchHealthCheck(configuration);

            return services;
        }
    }
}
