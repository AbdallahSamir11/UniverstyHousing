using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.ConfigurationClasses
{
    internal class PhaseConfiguration : IEntityTypeConfiguration<Phase>
    {
        public void Configure(EntityTypeBuilder<Phase> builder)
        {
            builder.Property(p => p.IsOpened)
               .HasComputedColumnSql(
                   "CASE WHEN GETUTCDATE() >= CAST(StartDate AS DATETIME) AND GETUTCDATE() <= CAST(EndDate AS DATETIME) THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END",
                   stored: false
               );
        }
    }
}
