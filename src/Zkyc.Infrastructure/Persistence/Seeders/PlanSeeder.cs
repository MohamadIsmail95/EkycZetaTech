using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Zkyc.Domain.Kyc.Plans;

namespace Zkyc.Infrastructure.Persistence.Seeders
{
    public sealed class PlanSeeder(
        IServiceScopeFactory scopeFactory,
        IHostEnvironment env,
        ILogger<PlanSeeder> logger
    ): IHostedService
    {

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<ZkycDbContext>();
            // Check if plans already exist
            if (!env.IsDevelopment() || await db.Set<Plan>().AnyAsync())
            {
                logger.LogInformation("Seeding plans stopped: not in development environment or plans already exist.");
                return; // Plans already seeded
            }
            
            logger.LogInformation("Seeding plans into the database...");
            var plans = new List<Plan>
            {
                // Free Plan
                new Plan
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "Free",
                    Description = "Free tier for testing and small projects",
                    Code = "plan00_v1",
                    MinimumMonthlyCommitment = 0,
                    VerificationPrice = 0,
                    CreatedAt = DateTimeOffset.UtcNow,
                    Features = new List<PlanFeature>
                    {
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Session Video Recording",
                            Description = "Enable video recording for sessions",
                            Key = "session_video_recording",
                            Value = "false",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Custom Branding",
                            Description = "Custom branding options",
                            Key = "custom_branding",
                            Value = "false",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Data Retention",
                            Description = "Data retention period in years",
                            Key = "data_retention",
                            Value = "1",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Receive Email Notification on session status changed",
                            Description = "Get email notifications when session status changes",
                            Key = "email_notification_session_status",
                            Value = "false",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Delete Session Via API",
                            Description = "Ability to delete sessions via API",
                            Key = "delete_session_api",
                            Value = "false",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Rate per Minute",
                            Description = "API rate limit per minute",
                            Key = "rate_per_minute",
                            Value = "10",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Webhook Extended Events",
                            Description = "Access to extended webhook events",
                            Key = "webhook_extended_events",
                            Value = "false",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Number of applications",
                            Description = "Maximum number of applications allowed",
                            Key = "number_of_applications",
                            Value = "1",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Number of session attempts",
                            Description = "Maximum number of session attempts per month",
                            Key = "number_of_session_attempts",
                            Value = "100",
                            CreatedAt = DateTimeOffset.UtcNow
                        }
                    }
                },

                // Basic Plan
                new Plan
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "Basic",
                    Description = "Basic plan for growing businesses",
                    Code = "plan01_v1",
                    MinimumMonthlyCommitment = 49.99m,
                    VerificationPrice = 0.50m,
                    CreatedAt = DateTimeOffset.UtcNow,
                    Features = new List<PlanFeature>
                    {
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Session Video Recording",
                            Description = "Enable video recording for sessions",
                            Key = "session_video_recording",
                            Value = "true",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Custom Branding",
                            Description = "Custom branding options",
                            Key = "custom_branding",
                            Value = "false",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Data Retention",
                            Description = "Data retention period in years",
                            Key = "data_retention",
                            Value = "2",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Receive Email Notification on session status changed",
                            Description = "Get email notifications when session status changes",
                            Key = "email_notification_session_status",
                            Value = "true",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Delete Session Via API",
                            Description = "Ability to delete sessions via API",
                            Key = "delete_session_api",
                            Value = "false",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Rate per Minute",
                            Description = "API rate limit per minute",
                            Key = "rate_per_minute",
                            Value = "30",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Webhook Extended Events",
                            Description = "Access to extended webhook events",
                            Key = "webhook_extended_events",
                            Value = "false",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Number of applications",
                            Description = "Maximum number of applications allowed",
                            Key = "number_of_applications",
                            Value = "3",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Number of session attempts",
                            Description = "Maximum number of session attempts per month",
                            Key = "number_of_session_attempts",
                            Value = "1000",
                            CreatedAt = DateTimeOffset.UtcNow
                        }
                    }
                },

                // Professional Plan
                new Plan
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "Professional",
                    Description = "Professional plan with advanced features",
                    Code = "plan02_v1",
                    MinimumMonthlyCommitment = 199.99m,
                    VerificationPrice = 0.35m,
                    CreatedAt = DateTimeOffset.UtcNow,
                    Features = new List<PlanFeature>
                    {
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Session Video Recording",
                            Description = "Enable video recording for sessions",
                            Key = "session_video_recording",
                            Value = "true",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Custom Branding",
                            Description = "Custom branding options",
                            Key = "custom_branding",
                            Value = "true",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Data Retention",
                            Description = "Data retention period in years",
                            Key = "data_retention",
                            Value = "5",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Receive Email Notification on session status changed",
                            Description = "Get email notifications when session status changes",
                            Key = "email_notification_session_status",
                            Value = "true",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Delete Session Via API",
                            Description = "Ability to delete sessions via API",
                            Key = "delete_session_api",
                            Value = "true",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Rate per Minute",
                            Description = "API rate limit per minute",
                            Key = "rate_per_minute",
                            Value = "100",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Webhook Extended Events",
                            Description = "Access to extended webhook events",
                            Key = "webhook_extended_events",
                            Value = "true",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Number of applications",
                            Description = "Maximum number of applications allowed",
                            Key = "number_of_applications",
                            Value = "10",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Number of session attempts",
                            Description = "Maximum number of session attempts per month",
                            Key = "number_of_session_attempts",
                            Value = "10000",
                            CreatedAt = DateTimeOffset.UtcNow
                        }
                    }
                },

                // Enterprise Plan
                new Plan
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "Enterprise",
                    Description = "Enterprise plan with unlimited features",
                    Code = "plan03_v1",
                    MinimumMonthlyCommitment = 999.99m,
                    VerificationPrice = 0.20m,
                    CreatedAt = DateTimeOffset.UtcNow,
                    Features = new List<PlanFeature>
                    {
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Session Video Recording",
                            Description = "Enable video recording for sessions",
                            Key = "session_video_recording",
                            Value = "true",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Custom Branding",
                            Description = "Custom branding options",
                            Key = "custom_branding",
                            Value = "true",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Data Retention",
                            Description = "Data retention period in years",
                            Key = "data_retention",
                            Value = "10",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Receive Email Notification on session status changed",
                            Description = "Get email notifications when session status changes",
                            Key = "email_notification_session_status",
                            Value = "true",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Delete Session Via API",
                            Description = "Ability to delete sessions via API",
                            Key = "delete_session_api",
                            Value = "true",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Rate per Minute",
                            Description = "API rate limit per minute",
                            Key = "rate_per_minute",
                            Value = "500",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Webhook Extended Events",
                            Description = "Access to extended webhook events",
                            Key = "webhook_extended_events",
                            Value = "true",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Number of applications",
                            Description = "Maximum number of applications allowed",
                            Key = "number_of_applications",
                            Value = "unlimited",
                            CreatedAt = DateTimeOffset.UtcNow
                        },
                        new PlanFeature
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = "Number of session attempts",
                            Description = "Maximum number of session attempts per month",
                            Key = "number_of_session_attempts",
                            Value = "unlimited",
                            CreatedAt = DateTimeOffset.UtcNow
                        }
                    }
                }
            };

            await db.Set<Plan>().AddRangeAsync(plans);
            await db.SaveChangesAsync();
            logger.LogInformation("Seeding plans completed successfully.");
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
