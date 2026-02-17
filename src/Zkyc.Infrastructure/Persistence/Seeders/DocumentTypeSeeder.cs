using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Zkyc.Domain.Kyc.Generic;

namespace Zkyc.Infrastructure.Persistence.Seeders
{
    public sealed class DocumentTypeSeeder(
        IServiceScopeFactory scopeFactory,
        IHostEnvironment env,
        ILogger<DocumentTypeSeeder> logger
    ) : IHostedService
    {
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<ZkycDbContext>();

            // Check if document types already exist
            if (!env.IsDevelopment() || await db.Set<DocumentType>().AnyAsync(cancellationToken))
            {
                logger.LogInformation("Seeding document types stopped: not in development environment or document types already exist.");
                return;
            }

            logger.LogInformation("Seeding document types into the database...");

            var documentTypes = new List<DocumentType>
            {
                new DocumentType
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "ID Card",
                    Code = "id_card",
                    DefaultRequireBothSides = true
                },
                new DocumentType
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "Passport",
                    Code = "passport",
                    DefaultRequireBothSides = false
                },
                new DocumentType
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "Driver's License",
                    Code = "drivers_license",
                    DefaultRequireBothSides = true
                },
                new DocumentType
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "Residence Permit",
                    Code = "residence_permit",
                    DefaultRequireBothSides = true
                }
            };

            await db.Set<DocumentType>().AddRangeAsync(documentTypes, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Seeding document types completed successfully.");
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
