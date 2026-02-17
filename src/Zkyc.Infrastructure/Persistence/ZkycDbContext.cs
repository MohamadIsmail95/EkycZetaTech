using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Zkyc.Domain.Kyc.Clients;
using Zkyc.Domain.Kyc.Generic;
using Zkyc.Domain.Kyc.Payments;
using Zkyc.Domain.Kyc.Plans;
using Zkyc.Domain.Kyc.Subscriptions;
using Zkyc.Domain.Kyc.Users;
using Zkyc.Domain.Kyc.Workflows;

namespace Zkyc.Infrastructure.Persistence
{
    public class ZkycDbContext : IdentityDbContext<KycUser, IdentityRole, string>
    {
        // Client related
        public DbSet<Application> Applications { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<ApiKey> ApiKeys { get; set; }
        public DbSet<Webhook> Webhooks { get; set; }

        // Generic/Reference data
        public DbSet<Continent> Continents { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<DocumentType> DocumentTypes { get; set; }
        public DbSet<AppConfig> AppConfigs { get; set; }

        // Plans
        public DbSet<Plan> Plans { get; set; }
        public DbSet<PlanFeature> PlanFeatures { get; set; }
        public DbSet<PlanStepPrice> PlanStepPrices { get; set; }

        // Subscriptions
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<BillingPeriod> BillingPeriods { get; set; }
        public DbSet<SubscriptionFeature> SubscriptionFeatures { get; set; }
        public DbSet<SubscriptionStepPrice> SubscriptionStepPrices { get; set; }
        public DbSet<StepUsage> StepUsages { get; set; }

        // Workflows
        public DbSet<Workflow> Workflows { get; set; }
        public DbSet<Step> Steps { get; set; }
        public DbSet<AddOn> AddOns { get; set; }
        public DbSet<WorkflowConfiguration> WorkflowConfigurations { get; set; }

        // Payments
        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<WalletTransaction> WalletTransactions { get; set; }
        public DbSet<Payment> Payments { get; set; }

        //otp
        public DbSet<OtpRecord> OtpRecords { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public ZkycDbContext(DbContextOptions<ZkycDbContext> options) : base(options)
        {
        }
        override protected void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(ZkycDbContext).Assembly);
        }
    }
}