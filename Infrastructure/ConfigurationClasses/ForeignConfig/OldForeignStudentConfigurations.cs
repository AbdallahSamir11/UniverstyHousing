using Domain.Entities.Students.ForeignStudents;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.ConfigurationClasses.ForeignConfig
{
    internal class OldForeignStudentConfigurations : IEntityTypeConfiguration<OldForeignStudent>
    {
        public void Configure(EntityTypeBuilder<OldForeignStudent> builder)
        {
            builder.Property(e => e.RatingOfTheLastYear)
               .HasColumnName("RatingOfTheLastYear")
               .HasMaxLength(100);

            builder.Property(e => e.RatingPercentage)
                   .HasColumnName("RatingPercentage");

            builder.Property(e => e.HousingInPreviousYears)
                   .HasColumnName("HousingInPreviousYears")
                   .HasMaxLength(100);

        }
    }
}
