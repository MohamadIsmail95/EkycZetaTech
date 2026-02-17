using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zkyc.Domain.Kyc.Subscriptions;

namespace Zkyc.Infrastructure.Persistence.Configurations.Subscriptions
{
    public class StepUsageConfiguration : IEntityTypeConfiguration<StepUsage>
    {
        public void Configure(EntityTypeBuilder<StepUsage> builder)
        {
            builder.HasKey(su => new { su.BillingPeriodId, su.StepId });

            //builder.HasOne(su => su.BillingPeriod)
            //       .WithMany()
            //       .HasForeignKey(su => su.BillingPeriodId)
            //       .OnDelete(DeleteBehavior.Cascade);

            //builder.HasOne(su => su.Step)
            //       .WithMany()
            //       .HasForeignKey(su => su.StepId)
            //       .OnDelete(DeleteBehavior.Cascade);
        }
    }
}