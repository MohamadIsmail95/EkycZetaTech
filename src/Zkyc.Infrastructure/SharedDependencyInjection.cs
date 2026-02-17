using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Zkyc.Infrastructure.Options;
using Zkyc.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Zkyc.Infrastructure
{
    public static class SharedDependencyInjection
    {
        public static IServiceCollection AddSharedInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            services.AddOptions<SqlOptions>()
            .Bind(config.GetSection(SqlOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

            services.AddDbContext<ZkycDbContext>((sp, opt) =>
            {
                var sql = sp.GetRequiredService<IOptions<SqlOptions>>().Value;
                opt.UseNpgsql(sql.ConnectionString, sqlOpt =>
                    {
                        sqlOpt.EnableRetryOnFailure(5); // transient fault handling
                    });
            });
            return services;
        }
    }
}