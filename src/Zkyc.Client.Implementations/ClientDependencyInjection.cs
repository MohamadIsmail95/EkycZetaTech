using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Zkyc.Client.Application.Interfaces;
using Zkyc.Client.Implementations.Services;
using Zkyc.Domain.Kyc.Users;
using Zkyc.Infrastructure.Options;
using Zkyc.Infrastructure.Persistence;
using Zkyc.Notifications.EmailService.Interfaces;
using Zkyc.Notifications.EmailService.Services;

namespace Zkyc.Client.Implementations
{
    public static class ClientDependencyInjection
    {
        public static IServiceCollection AddClientInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            services.AddIdentity<KycUser, IdentityRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 6;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = true;

            }).AddEntityFrameworkStores<ZkycDbContext>()
            .AddDefaultTokenProviders();
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                var jwtSettings = config.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
                    ?? throw new InvalidOperationException($"JWT configuration section '{JwtOptions.SectionName}' is missing or invalid.");
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),

                };
            });



            //Add client services
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<IEmailSender, EmailSender>();
            services.AddScoped<IUserOtpService, UserOtpService>();
            services.AddScoped<IClientService, ClientService>();
            services.AddScoped<IGenericListService, GenericListService>();

            return services;
        }
    }
}