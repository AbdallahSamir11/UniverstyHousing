using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Reflection.Emit;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities.Students.EgyptianStudents;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Domain.Entities;
using Domain.Entities.Students;
using Domain.Entities.Students.ForeignStudents;
using UniHousing.Core.Entities;

namespace Infrastructure
{
    public class AppIdentityDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppIdentityDbContext(DbContextOptions<AppIdentityDbContext> options) : base(options)
        {
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<NewEgyptianStudent>()
                 .HasBaseType<Student>();

            modelBuilder.Entity<OldEgyptianStudent>()
                .HasBaseType<Student>();

            modelBuilder.Entity<NewForeignStudent>()
                .HasBaseType<Student>();

            modelBuilder.Entity<OldForeignStudent>()
                .HasBaseType<Student>();


            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            base.OnModelCreating(modelBuilder);


        }


        public DbSet<Student> Students { get; set; }

        public DbSet<AcceptedStudent> AcceptedStudents { get; set; }

        public DbSet<Phase> Phases { get; set; }

        public DbSet<Building> Buildings { get; set; }

        public DbSet<Room> Rooms { get; set; }

        public DbSet<StudentLeave> StudentLeave { get; set; }




    }
}
