using Domain.Entities.Students.EgyptianStudents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.ConfigurationClasses.EgyptianConfig
{
    internal class NewEgyptianStudentConfigurations : IEntityTypeConfiguration<NewEgyptianStudent>
    {
        public void Configure(EntityTypeBuilder<NewEgyptianStudent> builder)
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
