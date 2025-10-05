using Domain.Entities.Students;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.ConfigurationClasses
{
    internal class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasIndex(s => s.NationalIdOrPassportNumber).IsUnique();

            builder.HasOne(s => s.User)
               .WithOne(u => u.Student)
               .HasForeignKey<Student>(s => s.UserId)
               .IsRequired()
               .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(s => s.AcceptedStudent)
               .WithOne(a => a.Student) 
               .HasForeignKey<AcceptedStudent>(a => a.StudentId);


 
            builder.Property(s=> s.RatingOfTheLastYear)
                   .HasMaxLength(100)
            .IsRequired(false);

            builder.HasMany(s => s.StudentLeaves)
           .WithOne(l => l.Student)
           .HasForeignKey(l => l.StudentId)
           .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(s => s.Room)
                .WithMany(r => r.Students)
                .HasForeignKey(s => s.RoomId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(s => s.RoomId);

            builder.HasIndex(s => s.AcademicYear);
        }
    }
}
