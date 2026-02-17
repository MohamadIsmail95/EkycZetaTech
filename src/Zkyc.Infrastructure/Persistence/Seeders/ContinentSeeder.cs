using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Zkyc.Domain.Kyc.Generic;

namespace Zkyc.Infrastructure.Persistence.Seeders
{
    public sealed class ContinentSeeder(
        IServiceScopeFactory scopeFactory,
        IHostEnvironment env,
        ILogger<ContinentSeeder> logger
    ) : IHostedService
    {
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<ZkycDbContext>();

            // Check if continents already exist
            if (!env.IsDevelopment() || await db.Set<Continent>().AnyAsync(cancellationToken))
            {
                logger.LogInformation("Seeding continents stopped: not in development environment or continents already exist.");
                return;
            }

            logger.LogInformation("Seeding continents into the database...");

            var continents = new List<Continent>
            {
                new Continent
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "Africa",
                    Code = "AF"
                },
                new Continent
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "Antarctica",
                    Code = "AN"
                },
                new Continent
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "Asia",
                    Code = "AS"
                },
                new Continent
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "Europe",
                    Code = "EU"
                },
                new Continent
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "North America",
                    Code = "NA"
                },
                new Continent
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "Oceania",
                    Code = "OC"
                },
                new Continent
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "South America",
                    Code = "SA"
                }
            };

            await db.Set<Continent>().AddRangeAsync(continents, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Seeding continents completed successfully.");
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
