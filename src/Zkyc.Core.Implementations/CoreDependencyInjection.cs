using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Zkyc.Core.Implementations
{
    public static class CoreDependencyInjection
    {
        public static IServiceCollection AddCoreInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            
            // Core specific DI registrations can be added here in the future
            return services;
        }
    }
}