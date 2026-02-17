using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Zkyc.Domain.Kyc.Workflows;

namespace Zkyc.Infrastructure.Persistence.Seeders
{
    public sealed class StepSeeder(
        IServiceScopeFactory scopeFactory,
        IHostEnvironment env,
        ILogger<StepSeeder> logger
    ) : IHostedService
    {
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<ZkycDbContext>();

            // Check if steps already exist
            if (!env.IsDevelopment() || await db.Set<Step>().AnyAsync(cancellationToken))
            {
                logger.LogInformation("Seeding steps stopped: not in development environment or steps already exist.");
                return; // Steps already seeded
            }

            logger.LogInformation("Seeding steps into the database...");

            var steps = new List<Step>
            {
                new Step
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "ID Verification",
                    Code = "step_id_verification",
                    Icon = "id-card",
                    Description = "Verify identity documents such as passports, driver's licenses, and national ID cards",
                    Order = 1
                },
                new Step
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "Face Match",
                    Code = "step_face_match",
                    Icon = "face-scan",
                    Description = "Compare the face on the identity document with a live selfie to ensure they match",
                    Order = 2
                },
                new Step
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "Liveness Check",
                    Code = "step_liveness_check",
                    Icon = "video-camera",
                    Description = "Verify that the person is physically present and not using a photo or video recording",
                    Order = 3
                },
                new Step
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "AML Screening",
                    Code = "step_aml_screening",
                    Icon = "shield-check",
                    Description = "Screen against Anti-Money Laundering (AML), sanctions, and politically exposed persons (PEP) watchlists",
                    Order = 4
                }
            };

            await db.Set<Step>().AddRangeAsync(steps, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Seeding steps completed successfully.");
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
