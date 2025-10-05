using Domain.Entities.Students.ForeignStudents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.ConfigurationClasses.ForeignConfig
{
    internal class NewForeignStudentConfigurations : IEntityTypeConfiguration<NewForeignStudent>
    {
        public void Configure(EntityTypeBuilder<NewForeignStudent> builder)
        {
            builder.Property(e => e.HighSchoolDivision)
               .HasColumnName("HighSchoolDivision")
               .HasMaxLength(100);

            builder.Property(e => e.HighSchoolGPA)
                   .HasColumnName("HighSchoolGPA");

            builder.Property(e => e.HighSchoolPercentage)
                   .HasColumnName("HighSchoolPercentage");

        }
    }
}
