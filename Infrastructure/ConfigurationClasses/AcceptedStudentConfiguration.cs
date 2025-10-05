using Domain.Entities.Students;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.ConfigurationClasses
{
    internal class AcceptedStudentConfiguration : IEntityTypeConfiguration<AcceptedStudent>
    {
        public void Configure(EntityTypeBuilder<AcceptedStudent> builder)
        {
            builder.HasIndex(a => a.StudentId).IsUnique();
        }
    }
}
