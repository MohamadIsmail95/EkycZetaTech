using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Zkyc.Domain.Kyc.Generic;

namespace Zkyc.Infrastructure.Persistence.Seeders
{
    public sealed class DocumentSeeder(
        IServiceScopeFactory scopeFactory,
        IHostEnvironment env,
        ILogger<DocumentSeeder> logger
    ) : IHostedService
    {
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<ZkycDbContext>();

            // Check if documents already exist
            if (!env.IsDevelopment() || await db.Set<Document>().AnyAsync(cancellationToken))
            {
                logger.LogInformation("Seeding documents stopped: not in development environment or documents already exist.");
                return;
            }

            logger.LogInformation("Seeding documents into the database...");

            // Get UAE country
            var uae = await db.Set<Country>().FirstOrDefaultAsync(c => c.Code == "ARE", cancellationToken);
            if (uae == null)
            {
                logger.LogError("UAE country not found. Make sure CountrySeeder runs before DocumentSeeder.");
                return;
            }

            // Get document types
            var documentTypes = await db.Set<DocumentType>().ToListAsync(cancellationToken);
            var idCard = documentTypes.FirstOrDefault(dt => dt.Code == "id_card");
            var passport = documentTypes.FirstOrDefault(dt => dt.Code == "passport");
            var driversLicense = documentTypes.FirstOrDefault(dt => dt.Code == "drivers_license");
            var residencePermit = documentTypes.FirstOrDefault(dt => dt.Code == "residence_permit");

            if (idCard == null || passport == null || driversLicense == null || residencePermit == null)
            {
                logger.LogError("One or more document types not found. Make sure DocumentTypeSeeder runs before DocumentSeeder.");
                return;
            }

            var documents = new List<Document>
            {
                new Document
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "UAE Emirates ID Card",
                    Code = "uae_emirates_id",
                    RequireBothSides = true,
                    IssueCountryId = uae.Id,
                    DocumentTypeId = idCard.Id,
                    IsActive = true
                },
                new Document
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "UAE Passport",
                    Code = "uae_passport",
                    RequireBothSides = false,
                    IssueCountryId = uae.Id,
                    DocumentTypeId = passport.Id,
                    IsActive = true
                },
                new Document
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "UAE Driver's License",
                    Code = "uae_drivers_license",
                    RequireBothSides = true,
                    IssueCountryId = uae.Id,
                    DocumentTypeId = driversLicense.Id,
                    IsActive = true
                },
                new Document
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "UAE Residence Permit",
                    Code = "uae_residence_permit",
                    RequireBothSides = true,
                    IssueCountryId = uae.Id,
                    DocumentTypeId = residencePermit.Id,
                    IsActive = true
                }
            };

            await db.Set<Document>().AddRangeAsync(documents, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Seeding documents completed successfully.");
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
