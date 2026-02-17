using Microsoft.Extensions.DependencyInjection;

namespace Zkyc.Infrastructure.Persistence.Seeders
{
    public static class ZkycDISeeders
    {
        public static IServiceCollection ApplySeeders(this IServiceCollection services)
        {
            services.AddHostedService<ContinentSeeder>();
            services.AddHostedService<CountrySeeder>();
            services.AddHostedService<DocumentTypeSeeder>();
            services.AddHostedService<DocumentSeeder>();
            services.AddHostedService<PlanSeeder>();
            services.AddHostedService<StepSeeder>();

            return services;
        }
    }
}