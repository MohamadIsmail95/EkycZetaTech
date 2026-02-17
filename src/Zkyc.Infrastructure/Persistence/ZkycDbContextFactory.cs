using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Zkyc.Infrastructure.Persistence
{
    public class ZkycDbContextFactory : IDesignTimeDbContextFactory<ZkycDbContext>
    {
        public ZkycDbContext CreateDbContext(string[] args)
        {
            var basePath = Path.Combine(Directory.GetCurrentDirectory(), "../Zkyc.Client.Api");

            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json")
                .Build();


            var optionsBuilder = new DbContextOptionsBuilder<ZkycDbContext>();

            optionsBuilder.UseNpgsql(
                configuration["Sql:ConnectionString"]);

            return new ZkycDbContext(optionsBuilder.Options);
        }
    }
}
