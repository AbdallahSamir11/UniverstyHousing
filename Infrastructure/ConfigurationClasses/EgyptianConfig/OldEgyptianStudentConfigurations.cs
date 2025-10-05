using Domain.Entities.Students.EgyptianStudents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.ConfigurationClasses.EgyptianConfig
{
    internal class OldEgyptianStudentConfigurations : IEntityTypeConfiguration<OldEgyptianStudent>
    {
        public void Configure(EntityTypeBuilder<OldEgyptianStudent> builder)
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
