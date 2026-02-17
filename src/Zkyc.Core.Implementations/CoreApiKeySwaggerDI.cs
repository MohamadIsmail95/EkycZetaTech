
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;

namespace Zkyc.Core.Implementations
{
    public static class CoreApiKeySwaggerDI
    {
        public static IServiceCollection AddApiKeySwagger(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
                {
                    Description = "API Key authentication using the X-Api-Key header. Example: \"X-Api-Key: your-key-here\"",
                    Name = "X-Api-Key",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "ApiKeyScheme"
                });

                // 🔗 Apply globally to all endpoints
                c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecuritySchemeReference("ApiKey", document, externalResource: null),
                        new List<string>()
                    }
                });
            });
            return services;
        }
    }
}