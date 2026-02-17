using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace Zkyc.Infrastructure
{
    public static class LoggingDependencyInjection
    {
        public static IServiceCollection AddLoggingInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            // Configure Serilog from appsettings.json
            // All sinks, enrichers, and filters are configured via configuration
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(config)
                .Enrich.WithProperty("Application", "Zkyc")
                .CreateLogger();

            return services;
        }
    }
}